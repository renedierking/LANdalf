using API.DTOs;
using API.Models;
using API.Services;
using LANdalf.API.DTOs;
using LANdalf.API.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace API.Handler {
    public class PcDeviceHandler {
        private readonly IAppDbService _appDbService;
        private readonly WakeOnLanService _wolService;
        private readonly ILogger<PcDeviceHandler> _logger;

        public PcDeviceHandler(IAppDbService appDbService, WakeOnLanService wolService, ILogger<PcDeviceHandler> logger) {
            _appDbService = appDbService ?? throw new ArgumentNullException(nameof(appDbService));
            _wolService = wolService ?? throw new ArgumentNullException(nameof(wolService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IResult> GetAllDevices(CancellationToken cancellationToken) {
            var pcs = await _appDbService.GetAllPcDevicesAsync(cancellationToken);
            var result = pcs.Select(pc => pc.ToDto())
                .ToList();
            return Results.Ok(result);
        }

        public async Task<IResult> GetDeviceById(int id, CancellationToken cancellationToken) {
            var pc = await _appDbService.GetPcDeviceByIdAsync(id, cancellationToken);
            if (pc == null) {
                return CreateNotFoundResult($"PC device with ID {id} not found");
            }

            var result = pc.ToDto();
            return Results.Ok(result);
        }

        public async Task<IResult> AddDevice(PcCreateDto dto, CancellationToken cancellationToken) {
            if (ValidateDevice(dto.Name, dto.GroupName, dto.MacAddress, dto.IpAddress, dto.BroadcastAddress, out var mac, out var ip, out var broadcast) is { } error) {
                return CreateBadRequestResult(error);
            }

            var pc = new PcDevice {
                Name = dto.Name,
                MacAddress = mac,
                IpAddress = ip,
                BroadcastAddress = broadcast,
                GroupName = string.IsNullOrWhiteSpace(dto.GroupName) ? null : dto.GroupName.Trim()
            };

            var createdPc = await _appDbService.CreatePcDeviceAsync(pc, cancellationToken);

            var result = createdPc.ToDto();
            return Results.Created($"/api/pc-devices/{createdPc.Id}", result);
        }

        public async Task<IResult> SetDevice(int id, PcDeviceDTO dto, CancellationToken cancellationToken) {
            var pc = await _appDbService.GetPcDeviceByIdAsync(id, cancellationToken);
            if (pc == null) {
                return CreateNotFoundResult($"PC device with ID {id} not found");
            }
            if (ValidateDevice(dto.Name, dto.GroupName, dto.MacAddress, dto.IpAddress, dto.BroadcastAddress, out var mac, out var ip, out var broadcast) is { } error) {
                return CreateBadRequestResult(error);
            }

            pc.Name = dto.Name;
            pc.MacAddress = mac;
            pc.IpAddress = ip;
            pc.BroadcastAddress = broadcast;
            pc.GroupName = string.IsNullOrWhiteSpace(dto.GroupName) ? null : dto.GroupName.Trim();
            await _appDbService.UpdatePcDeviceAsync(pc, cancellationToken);

            return Results.NoContent();
        }

        public async Task<IResult> DeleteDevice(int id, CancellationToken cancellationToken) {
            var deleted = await _appDbService.DeletePcDeviceAsync(id, cancellationToken);
            if (!deleted) {
                return CreateNotFoundResult($"PC device with ID {id} not found");
            }
            return Results.NoContent();
        }

        public async Task<IResult> WakeDevice(int id, CancellationToken cancellationToken) {
            var pc = await _appDbService.GetPcDeviceByIdAsync(id, cancellationToken);
            if (pc == null) {
                return CreateNotFoundResult($"PC device with ID {id} not found");
            }
            await _wolService.Wake(pc.MacAddress, pc.BroadcastAddress, cancellationToken);

            // Log the wake command event
            var deviceEvent = new Models.DeviceEvent {
                PcDeviceId = pc.Id,
                EventType = "WakeCommandSent",
                Timestamp = DateTime.UtcNow,
                Details = $"MAC: {pc.MacAddress}, Broadcast: {pc.BroadcastAddress?.ToString() ?? "default"}"
            };
            await _appDbService.CreateDeviceEventAsync(deviceEvent, cancellationToken);

            _logger.LogDebug("Wake-on-LAN packet sent to device {DeviceId} ({DeviceName}, MAC: {MacAddress})", id, pc.Name, pc.MacAddress);
            return Results.Ok(new { message = $"Wake-on-LAN packet sent to {pc.Name}" });
        }

        private const int MaxNameLength = 64;

        /// <summary>Returns an error message, or null when the input is valid.</summary>
        private static string? ValidateDevice(
            string? name, string? groupName, string? macAddress, string? ipAddress, string? broadcastAddress,
            out PhysicalAddress mac, out IPAddress? ip, out IPAddress? broadcast) {
            mac = PhysicalAddress.None;
            ip = null;
            broadcast = null;

            if (string.IsNullOrWhiteSpace(name) || name.Length > MaxNameLength) {
                return $"Name is required and must be {MaxNameLength} characters or less";
            }
            if (groupName?.Trim().Length > MaxNameLength) {
                return $"Group must be {MaxNameLength} characters or less";
            }
            if (!PhysicalAddress.TryParse(macAddress, out var parsedMac) || parsedMac.GetAddressBytes().Length != 6) {
                return "MAC-Address invalid";
            }
            mac = parsedMac;
            if (ipAddress != null && !IPAddress.TryParse(ipAddress, out ip)) {
                return "IP-Address invalid";
            }
            // Magic packets are sent over an IPv4 socket
            if (broadcastAddress != null
                && (!IPAddress.TryParse(broadcastAddress, out broadcast) || broadcast.AddressFamily != AddressFamily.InterNetwork)) {
                return "Broadcast-Address invalid";
            }
            return null;
        }

        private IResult CreateBadRequestResult(string detail) {
            var problemDetails = new ProblemDetails {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Detail = detail
            };
            return Results.BadRequest(problemDetails);
        }

        private IResult CreateNotFoundResult(string detail) {
            var problemDetails = new ProblemDetails {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "The specified resource was not found.",
                Status = StatusCodes.Status404NotFound,
                Detail = detail
            };
            return Results.NotFound(problemDetails);
        }
    }
}
