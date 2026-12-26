using API.Data;
using API.Models;
using API.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using Xunit;

namespace API.Tests;

/// <summary>Runs the real pipeline (middleware, routing, SQLite) in Production mode with a temporary database.</summary>
public class ApiFactory : WebApplicationFactory<Program> {
    public const string SecretMessage = "internal detail that must not leak";
    protected string Root { get; } = Directory.CreateTempSubdirectory("landalf-tests-").FullName;

    protected override void ConfigureWebHost(IWebHostBuilder builder) {
        builder.UseEnvironment("Production");
        builder.UseContentRoot(Root);
        builder.UseSetting("DeviceMonitoring:Enabled", "false");
        builder.UseSetting("WakeSchedule:Enabled", "false");
        builder.UseSetting("Cors:FrontendUrl", "http://frontend.test:8080/");
        builder.ConfigureTestServices(services => {
            services.AddSingleton<IStartupFilter, LoopbackConnectionFilter>();
            services.RemoveAll<WakeOnLanService>();
            services.AddScoped<WakeOnLanService, ThrowingWakeOnLanService>();
        });
    }

    protected override void Dispose(bool disposing) {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(Root)) {
            Directory.Delete(Root, recursive: true);
        }
    }

    // TestServer sets no remote IP. Pretend the request comes from nginx on the same host.
    private sealed class LoopbackConnectionFilter : IStartupFilter {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app => {
            app.Use((context, nextMiddleware) => {
                context.Connection.RemoteIpAddress = IPAddress.Loopback;
                return nextMiddleware(context);
            });
            next(app);
        };
    }

    private sealed class ThrowingWakeOnLanService() : WakeOnLanService(NullLogger<WakeOnLanService>.Instance) {
        public override Task Wake(PhysicalAddress mac, IPAddress? broadcast, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException(SecretMessage);
    }
}

[Collection("Api pipeline")]
public class ApiPipelineTests : IClassFixture<ApiFactory> {
    private readonly ApiFactory _factory;
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    public ApiPipelineTests(ApiFactory factory) => _factory = factory;

    // Each test uses its own client IP (as nginx would forward it), so the rate limit of one does not affect others.
    private HttpClient CreateClient(string ip) {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Forwarded-For", ip);
        return client;
    }

    private async Task<int> AddDeviceAsync() {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var device = new PcDevice {
            Name = "PC",
            MacAddress = PhysicalAddress.Parse("001122334455"),
            IsOnline = true,
            OnlineSince = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc)
        };
        db.PcDevices.Add(device);
        await db.SaveChangesAsync(_ct);
        return device.Id;
    }

    [Theory]
    [InlineData(null, HttpStatusCode.NotFound)]                         // curl, scripts
    [InlineData("http://localhost", HttpStatusCode.NotFound)]           // same host
    [InlineData("https://localhost", HttpStatusCode.NotFound)]          // TLS terminated by a proxy
    [InlineData("http://frontend.test:8080", HttpStatusCode.NotFound)]  // configured frontend
    [InlineData("http://evil.test", HttpStatusCode.Forbidden)]
    [InlineData("http://localhost:1234", HttpStatusCode.Forbidden)]
    [InlineData("null", HttpStatusCode.Forbidden)]
    public async Task WriteRequest_IsCheckedAgainstOrigin(string? origin, HttpStatusCode expected) {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/pc-devices/99999/delete");
        if (origin != null) {
            request.Headers.Add("Origin", origin);
        }

        var response = await CreateClient("10.0.0.1").SendAsync(request, _ct);

        response.StatusCode.Should().Be(expected);
    }

    [Fact]
    public async Task Hub_RejectsForeignOrigin_EvenForGet() {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/hubs/devicestatus");
        request.Headers.Add("Origin", "http://evil.test");

        var response = await CreateClient("10.0.0.2").SendAsync(request, _ct);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RateLimit_IsAppliedPerForwardedClientIp() {
        var client = CreateClient("10.0.0.3");
        for (var i = 0; i < 300; i++) {
            (await client.GetAsync("/api/v1/pc-devices/99999", _ct)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        (await client.GetAsync("/api/v1/pc-devices/99999", _ct)).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        (await CreateClient("10.0.0.4").GetAsync("/api/v1/pc-devices/99999", _ct)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UnhandledException_DoesNotLeakMessage() {
        var id = await AddDeviceAsync();

        var response = await CreateClient("10.0.0.5").PostAsync($"/api/v1/pc-devices/{id}/wake", null, _ct);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var body = await response.Content.ReadAsStringAsync(_ct);
        body.Should().Contain("traceId").And.NotContain(ApiFactory.SecretMessage);
    }

    [Fact]
    public async Task Timestamps_AreReturnedAsUtc() {
        var id = await AddDeviceAsync();

        var body = await CreateClient("10.0.0.6").GetStringAsync($"/api/v1/pc-devices/{id}", _ct);

        body.Should().Contain("\"onlineSince\":\"2026-01-02T03:04:05Z\"");
    }

    [Theory]
    [InlineData("limit=-1")]
    [InlineData("limit=0")]
    [InlineData("limit=101")]
    [InlineData("offset=-1")]
    public async Task History_RejectsInvalidPaging(string query) {
        var response = await CreateClient("10.0.0.7").GetAsync($"/api/v1/pc-devices/1/history?{query}", _ct);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    public static TheoryData<string, string, string?, string?> InvalidDevices => new() {
        { "", "001122334455", null, null },
        { new string('x', 65), "001122334455", null, null },
        { "PC", "", null, null },
        { "PC", "0011223344", null, null },
        { "PC", "0011223344556677", null, null },
        { "PC", "001122334455", "ff02::1", null },
        { "PC", "001122334455", null, new string('x', 65) },
    };

    [Theory]
    [MemberData(nameof(InvalidDevices))]
    public async Task AddAndSetDevice_RejectInvalidInput(string name, string mac, string? broadcast, string? group) {
        var id = await AddDeviceAsync();
        var client = CreateClient("10.0.0.8");
        var dto = new { id, name, macAddress = mac, ipAddress = (string?)null, broadcastAddress = broadcast, isOnline = false, onlineSince = (DateTime?)null, groupName = group };

        (await client.PostAsJsonAsync("/api/v1/pc-devices/add", dto, _ct)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await client.PostAsJsonAsync($"/api/v1/pc-devices/{id}/set", dto, _ct)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
