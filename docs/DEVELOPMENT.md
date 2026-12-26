# Development Guide

## Build and Test

```bash
dotnet run --project src/API      # API on http://localhost:5215
dotnet test                      # API tests

cd src/UI
npm ci
npm run dev                      # UI on http://localhost:5173, uses the API above
npm run check && npm test        # UI type check and tests

# Docker images, from the repository root
docker compose -f dev/docker/docker-compose.yaml build

# All-in-one image, made from the two images above
docker build -t landalf --build-arg API_IMAGE=landalf-api --build-arg UI_IMAGE=landalf-ui .
```

You need the .NET 10 SDK and Node.js 26 LTS.

---

## Minimal API extension pattern

LANdalf uses a strategy pattern for Minimal API endpoint registration:

- Implement `IMinimalApiStrategy` in the API project.
- Register strategies through `AddMinimalApiStrategies()` (assembly scanning via `TryAddEnumerable` for idempotent registration).
- Strategies are applied in `Program.cs` via `MapMinimalApiStrategies(...)`.

This keeps `Program.cs` focused on composition and makes new endpoint groups plug-in friendly.

---

## Device monitoring configuration

The `DeviceMonitoringService` (in `src/API/Services/`) runs as a background `IHostedService` that automatically pings devices to track their online/offline status. Configuration is managed through the IOptions pattern in `appsettings.json`:

```json
"DeviceMonitoring": {
  "Enabled": true,
  "IntervalSeconds": 30,
  "TimeoutMilliseconds": 2000
}
```

- **Enabled**: Toggle device monitoring on/off
- **IntervalSeconds**: How often to ping devices (minimum 5 seconds)
- **TimeoutMilliseconds**: Ping timeout threshold (minimum 100ms)

Status changes are broadcast to connected clients via SignalR's `DeviceStatusHub`, enabling real-time UI updates without polling.

---

See [CONTRIBUTING.md](../CONTRIBUTING.md) for prerequisites, project structure, and development guidelines.
