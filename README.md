<div align="center">

# 🧙‍♂️ LANdalf

### *"You Shall Not Sleep!"*

**A Modern Wake-on-LAN Management Platform**

[![Latest Release](https://img.shields.io/github/v/release/renedierking/LANdalf?include_prereleases&label=Release&color=brightgreen)](https://github.com/renedierking/LANdalf/releases)
[![Build and Test](https://github.com/renedierking/LANdalf/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/renedierking/LANdalf/actions/workflows/build-and-test.yml)
[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Svelte](https://img.shields.io/badge/Svelte-5-FF3E00?logo=svelte&logoColor=white)](https://svelte.dev/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)

[Features](#-features) • [Quick Start](#-quick-start) • [Docs](#-documentation) • [Contributing](#-contributing)

</div>

---

## 📖 About

LANdalf is a web-based Wake-on-LAN management platform built with .NET 10.0 and Svelte. It lets you manage network devices and wake them remotely — deployable in seconds via Docker Compose.

## ✨ Features

- **Device Management** — Add, edit, and organize network devices with MAC address storage
- **Device Groups** — Organize devices into named categories (e.g., "Gaming", "Work", "Media Server") for better organization. Devices are shown by group and can be searched
- **Wake-on-LAN** — Send magic packets to wake sleeping devices remotely
- **Real-time Device Monitoring** — Automatic background pinging tracks online/offline status with configurable intervals (default 30s)
- **Live Status Updates** — SignalR WebSocket integration provides instant UI updates when device status changes (no manual refresh needed)
- **Online Timestamp Tracking** — See when devices came online with user-friendly time display ("5 minutes ago", "2 hours ago")
- **Wake Schedules** — Wake devices once or on selected weekdays
- **Light and dark mode** — Follows your system until you choose one
- **Notifications** — Toast notifications for add, edit, delete, and WoL actions
- **RESTful API** — Versioned API with OpenAPI documentation ([API Guide](docs/API_USAGE.md))
- **Docker Ready** — One-command deployment, cross-platform (Windows, Linux, macOS)

## Interface Preview

![LANdalf Home Interface](docs/images/home-interface.png)

## 🚀 Quick Start

Create a `docker-compose.yaml`:

<!-- BEGIN_DOCKER_COMPOSE -->
```yaml
services:
  api:
    image: ghcr.io/renedierking/landalf-api:latest
    container_name: landalf-api
    network_mode: host
    environment:
      - ASPNETCORE_URLS=http://127.0.0.1:5000 # Reachable only through the UI (http://<host>/api)
      - Cors__FrontendUrl=http://localhost # Adjust if NGINX_PORT != 80, e.g. http://localhost:8080
      # Docker Desktop (Windows/macOS): Uncomment and set your LAN broadcast for WoL to work.
      # - WOL_BROADCASTS=192.168.178.255
      - Serilog__MinimumLevel__Default=Information
      - Serilog__MinimumLevel__Override__Microsoft.AspNetCore=Warning
      - Serilog__MinimumLevel__Override__Microsoft.EntityFrameworkCore=Warning
    volumes:
      - api-data:/app/LANdalf_Data
      - api-logs:/app/logs
    restart: unless-stopped

  ui:
    image: ghcr.io/renedierking/landalf-ui:latest
    container_name: landalf-ui
    network_mode: host
    environment:
      - NGINX_PORT=80 # Change to any free port, then update Cors__FrontendUrl above
    depends_on:
      - api
    restart: unless-stopped
volumes:
  api-data:
  api-logs:
```
<!-- END_DOCKER_COMPOSE -->

```bash
docker compose up -d
```

- **UI**: http://localhost
- **API**: http://localhost/api/v1/pc-devices (through the UI; port 5000 is only reachable on the host itself)

> **Custom UI port:** Set `NGINX_PORT` (e.g. `8080`) and update `Cors__FrontendUrl` accordingly (e.g. `http://localhost:8080`).

> **Docker Desktop (Windows/macOS):** WoL magic packets won't reach your LAN by default. Uncomment `WOL_BROADCASTS` in the compose file and set it to your LAN broadcast address (e.g. `192.168.178.255`). See the [WoL Setup Guide](docs/WOL_SETUP.md#docker-desktop-windowsmacos-packets-sent-to-wrong-network) for details.

> For manual setup, platform-specific instructions, and troubleshooting, see the **[Installation Guide](docs/INSTALLATION.md)**.

## 📚 Documentation

| Guide | Description |
|-------|-------------|
| 🚀 **[Installation & Setup](docs/INSTALLATION.md)** | Docker & manual installation, configuration, troubleshooting |
| 🔧 **[Wake-on-LAN Setup](docs/WOL_SETUP.md)** | Device configuration, network setup, testing WoL |
| 📡 **[API Usage Guide](docs/API_USAGE.md)** | API reference, examples, error handling |
| 🏗️ **[Architecture](ARCHITECTURE.md)** | System design, tech stack, data flow, database schema |
| 🗺️ **[Roadmap](ROADMAP.md)** | Planned features and enhancements |

## 🛠️ Development

```bash
dotnet run --project src/API      # API on http://localhost:5215
dotnet test                      # API tests

cd src/UI
npm ci
npm run dev                      # UI on http://localhost:5173, uses the API above
npm run check && npm test        # UI type check and tests

docker compose -f dev/docker/docker-compose.yaml build   # Docker images (from the repository root)
```

### Minimal API extension pattern

LANdalf uses a strategy pattern for Minimal API endpoint registration:

- Implement `IMinimalApiStrategy` in the API project.
- Register strategies through `AddMinimalApiStrategies()` (assembly scanning via `TryAddEnumerable` for idempotent registration).
- Strategies are applied in `Program.cs` via `MapMinimalApiStrategies(...)`.

This keeps `Program.cs` focused on composition and makes new endpoint groups plug-in friendly.

### Device monitoring configuration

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

See **[CONTRIBUTING.md](CONTRIBUTING.md)** for prerequisites, project structure, and development guidelines.

## 🤝 Contributing

Contributions are welcome! Please read the **[Contributing Guide](CONTRIBUTING.md)** for the workflow and guidelines.

## 📄 License

MIT — see [LICENSE](LICENSE) for details.

## 📞 Support

- [GitHub Issues](https://github.com/renedierking/LANdalf/issues) · [GitHub Discussions](https://github.com/renedierking/LANdalf/discussions)

---

<div align="center">

Made with ❤️ by [renedierking](https://github.com/renedierking)

**If you find LANdalf helpful, please consider giving it a ⭐!**

</div>
