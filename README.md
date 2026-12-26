<div align="center">

# 🧙‍♂️ LANdalf

### *"You Shall Not Sleep!"*

Wake the computers on your network from the browser.<br>
Self-hosted, open source, running in a single container.

[![Release](https://img.shields.io/github/v/release/renedierking/LANdalf?include_prereleases&label=Release&color=brightgreen)](https://github.com/renedierking/LANdalf/releases)
[![Build and Test](https://github.com/renedierking/LANdalf/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/renedierking/LANdalf/actions/workflows/build-and-test.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

[Quick start](#quick-start) · [Configuration](#configuration) · [Documentation](#documentation) · [Changelog](CHANGELOG.md)

<img src="docs/images/devices-cards.png" alt="Device overview: each device is a switch, grouped by category, and lit up when the device is online" width="850">

</div>

## Features

- **Wake with one click:** every device is a switch that lights up when the device is online.
- **Live status:** LANdalf pings your devices in the background and updates the page without a reload.
- **Schedules:** wake a device once or on selected weekdays.
- **History:** see when a device came online, went offline or was sent a wake command.
- **Groups and search:** sort devices into groups such as "Gaming" or "Work" and find them quickly.
- **Light and dark mode:** follows your system until you choose one.
- **REST API:** wake and manage devices from your own scripts. See the [API guide](docs/API_USAGE.md).

<div align="center">
<img src="docs/images/schedules.png" alt="Schedules with wake time, weekdays and an on/off switch" width="850">
</div>

## Quick start

You need Docker with Compose. The images support amd64 and arm64, so a 64-bit Raspberry Pi works too.

```bash
curl -O https://raw.githubusercontent.com/renedierking/LANdalf/master/all-in-one/compose.yml
docker compose up -d
```

Open **http://localhost:8080**, or the address of your server with port 8080, and add your first device. If the port is already in use, change `ASPNETCORE_HTTP_PORTS` in [compose.yml](all-in-one/compose.yml).

### Before the first wake

The device itself must also allow Wake-on-LAN in its BIOS and network adapter settings. The [Wake-on-LAN guide](docs/WOL_SETUP.md) shows how.

> [!IMPORTANT]
> **Docker Desktop on Windows and macOS** needs two extra steps:
> 1. [Enable host networking](docs/INSTALLATION.md#important-host-network-mode) (Docker Desktop 4.34 or later).
> 2. Set `WOL_BROADCASTS` to the broadcast address of your network, for example `192.168.178.255`. Otherwise the wake packets [never leave the Docker VM](docs/WOL_SETUP.md#docker-desktop-windowsmacos-packets-sent-to-wrong-network).

> [!WARNING]
> LANdalf has no login. Anyone who can open the page can wake, edit and delete devices. Keep it inside your home network or VPN, or put a reverse proxy with authentication in front of it.

### Separate containers for UI and API

LANdalf is also available as two images, `landalf-ui` (nginx) and `landalf-api`. Use [docker-compose.yaml](docker-compose.yaml) for this setup. Existing installations keep working. To move to the single container and keep your data, follow the [installation guide](docs/INSTALLATION.md#switching-from-the-two-containers).

## Configuration

Set these under `environment` in `compose.yml`:

| Variable | Default | Purpose |
|----------|---------|---------|
| `ASPNETCORE_HTTP_PORTS` | `8080` | Port of LANdalf, 1024 or higher |
| `WOL_BROADCASTS` | not set | Additional broadcast addresses for wake packets, separated by commas |
| `Cors__FrontendUrl` | not set | Address shown in the browser. Only needed if a reverse proxy does not forward the original `Host` header |
| `DeviceMonitoring__IntervalSeconds` | `30` | Seconds between status checks (minimum 5) |
| `Serilog__File__Enabled` | `false` | Also write logs to files |

With separate containers, set the port with `NGINX_PORT` on the `ui` service and everything else on the `api` service.

The [installation guide](docs/INSTALLATION.md) covers logging, updates, setup without Docker and troubleshooting.

**Good to know:** schedules are stored in UTC, so they shift by an hour when daylight saving time starts or ends.

## Documentation

| Guide | Content |
|-------|---------|
| [Installation](docs/INSTALLATION.md) | Docker and manual setup, configuration, troubleshooting |
| [Wake-on-LAN](docs/WOL_SETUP.md) | Preparing devices and network, testing |
| [API](docs/API_USAGE.md) | Endpoints, examples, error handling |
| [Development](docs/DEVELOPMENT.md) | Building, running and testing locally |
| [Architecture](ARCHITECTURE.md) | System design, data flow, database schema |
| [Roadmap](ROADMAP.md) | Planned features |

## Contributing

Bug reports, ideas and pull requests are welcome. Open an [issue](https://github.com/renedierking/LANdalf/issues) or read the [contributing guide](CONTRIBUTING.md). Please report vulnerabilities as described in the [security policy](SECURITY.md).

LANdalf is built with .NET 10, Svelte 5, SignalR and SQLite, and released under the [MIT License](LICENSE).
