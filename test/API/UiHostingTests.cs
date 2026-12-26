using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using System.Net;
using Xunit;

namespace API.Tests;

/// <summary>Like the all-in-one image: the API with the UI files in wwwroot.</summary>
public sealed class UiFactory : ApiFactory {
    protected override void ConfigureWebHost(IWebHostBuilder builder) {
        var webRoot = Path.Combine(Root, "wwwroot");
        Directory.CreateDirectory(Path.Combine(webRoot, "_app", "immutable"));
        File.WriteAllText(Path.Combine(webRoot, "index.html"), "app page");
        File.WriteAllText(Path.Combine(webRoot, "_app", "immutable", "app.js"), "script");
        base.ConfigureWebHost(builder);
        builder.UseWebRoot(webRoot);
    }
}

[Collection("Api pipeline")] // Two hosts must not start at once: they share the static Serilog logger
public class UiHostingTests(ApiFactory apiOnly, UiFactory allInOne) : IClassFixture<ApiFactory>, IClassFixture<UiFactory> {
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/")]
    [InlineData("/schedules")]
    [InlineData("/apiary")]
    public async Task AppRoutes_ReturnTheAppPage(string path) {
        var response = await allInOne.CreateClient().GetAsync(path, _ct);

        (await response.Content.ReadAsStringAsync(_ct)).Should().Be("app page");
        response.Headers.CacheControl!.ToString().Should().Be("no-cache");
        response.Headers.GetValues("Content-Security-Policy").Should().Equal("frame-ancestors 'none'");
    }

    [Fact]
    public async Task HashedFiles_AreCached() {
        var response = await allInOne.CreateClient().GetAsync("/_app/immutable/app.js", _ct);

        (await response.Content.ReadAsStringAsync(_ct)).Should().Be("script");
        response.Headers.CacheControl!.ToString().Should().Contain("immutable");
    }

    [Theory]
    [InlineData("/api", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/unknown", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/pc-devices/1/wake", HttpStatusCode.NotFound)]
    [InlineData("/hubs/unknown", HttpStatusCode.NotFound)]
    [InlineData("/_app/immutable/missing.js", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/pc-devices", HttpStatusCode.OK)]
    public async Task OtherPaths_DoNotReturnTheAppPage(string path, HttpStatusCode expected) {
        var response = await allInOne.CreateClient().GetAsync(path, _ct);

        response.StatusCode.Should().Be(expected);
        (await response.Content.ReadAsStringAsync(_ct)).Should().NotBe("app page");
    }

    [Fact]
    public async Task WithoutUiFiles_NothingIsServed() =>
        (await apiOnly.CreateClient().GetAsync("/", _ct)).StatusCode.Should().Be(HttpStatusCode.NotFound);
}
