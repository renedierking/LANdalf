# Installation & Setup Guides

## Quick Links
- [All-in-One Container (Recommended)](#all-in-one-container-recommended)
- [Separate Containers](#separate-containers)
- [Manual Setup](#manual-setup)
- [Troubleshooting](#troubleshooting)

---

## All-in-One Container (Recommended)

The image `ghcr.io/renedierking/landalf` contains the UI and the API in one container. The API serves the UI itself, so there is no nginx and only one port.

You need [Docker](https://www.docker.com/products/docker-desktop) with Compose. Download [compose.yml](../all-in-one/compose.yml) into an empty folder and start it:

```bash
curl -O https://raw.githubusercontent.com/renedierking/LANdalf/master/all-in-one/compose.yml
docker compose up -d
```

- **UI**: http://localhost:8080
- **API**: http://localhost:8080/api/v1/pc-devices

The notes on [host network mode](#important-host-network-mode) apply here too. Change these settings under `environment` in `compose.yml`:

| Setting | Variable |
|---------|----------|
| Port | `ASPNETCORE_HTTP_PORTS` (default `8080`). Use 1024 or higher, because LANdalf does not run as root |
| Wake packets on Docker Desktop | `WOL_BROADCASTS`, for example `192.168.178.255` |
| Other API settings | Same variables as for the `api` service. `NGINX_PORT` has no effect |

### Switching from the Two Containers

Both setups use the same database and the same volume names. If you switch in the same folder, your devices and schedules stay. Stop the old containers first, because two running instances would send scheduled wake packets twice.

```bash
# In the folder with your docker-compose.yaml
docker compose down                                  # keeps the data; do not add -v
mv docker-compose.yaml docker-compose.yaml.bak
curl -O https://raw.githubusercontent.com/renedierking/LANdalf/master/all-in-one/compose.yml
docker compose up -d
```

Move your own settings such as `WOL_BROADCASTS` to the new file. The address changes to port 8080.

### Without Compose

```bash
docker run -d --name landalf --network host --restart unless-stopped \
  -v landalf-data:/app/LANdalf_Data \
  ghcr.io/renedierking/landalf:latest
```

### Updating

With Compose, see [Upgrading](#docker). Without Compose, run `docker pull ghcr.io/renedierking/landalf:latest` and `docker rm -f landalf`, then the `docker run` command again. The data stays in the volume.

---

## Separate Containers

This setup runs the UI (nginx) and the API in two containers.

### Prerequisites
- Docker & Docker Compose installed ([Download](https://www.docker.com/products/docker-desktop))
- ~300 MB disk space

### Important: Host Network Mode

⚠️ **LANdalf uses Docker's `host` network mode** to enable Wake-on-LAN functionality. Magic packets (UDP broadcasts) require access to the host network to reach devices on your local network.

**What this means:**
- The application uses your host machine's network directly
- No port mapping needed, the ports are used directly
- WoL magic packets are properly broadcast on your network
- The ports must be available on your host: 8080 for the all-in-one container, 80 and 5000 for separate containers

**Platform Support:**
- **Linux**: ✅ Full support - host network mode works natively
- **Windows/macOS**: ⚠️ Requires Docker Desktop 4.34+ with host networking enabled (opt-in feature). See [Docker Docs](https://docs.docker.com/engine/network/drivers/host/#docker-desktop) for setup.

**Enabling Host Networking on Docker Desktop (Windows/macOS):**
1. Sign in to your Docker account in Docker Desktop
2. Navigate to **Settings**
3. Under the **Resources** tab, select **Network**
4. Check **Enable host networking**
5. Select **Apply and restart**

**⚠️ Docker Desktop Limitations** (Windows/macOS):
- Host networking works at Layer 4 (TCP/UDP) only
- Containers cannot bind to host IP addresses directly
- **WoL broadcasts go to the Docker VM's internal network by default** — you must set `WOL_BROADCASTS` to your real LAN broadcast address (see below)
- If WoL doesn't work, use [Manual Setup](#manual-setup) instead

> **🔧 WoL on Docker Desktop (Windows/macOS):** Add `WOL_BROADCASTS=<your-LAN-broadcast>` to the API service's environment in `docker-compose.yaml`. For example, if your network is `192.168.178.0/24`, add `WOL_BROADCASTS=192.168.178.255`. Without this, magic packets are sent to the Docker VM's internal network and will not reach your devices. See the [WoL Setup Guide](WOL_SETUP.md#docker-desktop-windowsmacos-packets-sent-to-wrong-network) for details.

### One-Command Setup

```bash
# Clone and run
git clone https://github.com/renedierking/LANdalf.git
cd LANdalf
docker compose up -d
```

### Verify Installation
```bash
# Check running containers
docker compose ps

# Should show:
# NAME                   STATUS
# api                    Up 2 minutes
# ui                     Up 2 minutes
```

### Access the Application
- **UI**: http://localhost (or the port set in `NGINX_PORT`)
- **API**: http://localhost/api/v1/pc-devices (through the UI)

The interactive API docs (Scalar) are only available in development, see [Manual Setup](#manual-setup).

### Port Requirements
LANdalf requires the following ports on your host:
- **80/TCP** - UI server (HTTP), configurable via `NGINX_PORT`
- **5000/TCP** - API server (HTTP), bound to `127.0.0.1` only

If these ports are already in use, you'll need to use manual setup instead.

### Stopping & Cleanup
```bash
# Stop containers
docker compose down

# Remove data
docker compose down -v
```

---

## Manual Setup

### Prerequisites
- [.NET 10.0 SDK or later](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 26 LTS](https://nodejs.org/)
- Modern web browser (Chrome, Firefox, Edge, Safari)
- PowerShell or Bash terminal

### Step 1: Clone Repository
```bash
git clone https://github.com/renedierking/LANdalf.git
cd LANdalf
```

### Step 2: Build Project
```bash
dotnet build LANdalf.slnx
npm --prefix src/UI ci
```

### Step 3: Run Tests (Optional)
```bash
dotnet test
npm --prefix src/UI test
```

### Step 4: Start API (Terminal 1)
```bash
# PowerShell
cd src/API
dotnet run

# Or from root:
dotnet run --project src/API/API.csproj
```

Expected output:
```
...
Now listening on: http://localhost:5215
Now listening on: https://localhost:7206
```

### Step 5: Start UI (Terminal 2)
```bash
cd src/UI
npm run dev
```

The development server forwards `/api` and `/hubs` to `http://localhost:5215`.

### Step 6: Open in Browser
- **UI**: http://localhost:5173
- **API Docs**: http://localhost:5215/scalar/v1

---

## Configuration

### API Configuration

#### Environment Variables

```bash
# Linux/Mac
export Cors__FrontendUrl="https://your-frontend-url.com"

# PowerShell
$env:Cors__FrontendUrl="https://your-frontend-url.com"

# Docker (via docker-compose.yaml)
environment:
  - Cors__FrontendUrl=http://localhost
```

#### Serilog Logging Configuration

Serilog settings can be configured in `src/API/appsettings.json` or via environment variables.

**Common Docker environment variables:**

```yaml
environment:
  - Serilog__MinimumLevel__Default=Information
  - Serilog__MinimumLevel__Override__Microsoft.AspNetCore=Warning
  - Serilog__MinimumLevel__Override__Microsoft.EntityFrameworkCore=Warning
  # Optional: enable file logging (disabled by default)
  # - Serilog__File__Enabled=true
```

**Default behavior:**
- File logging is disabled by default (`Serilog:File:Enabled=false`)
- Console logging stays enabled

**Optional file sink settings:**

```yaml
environment:
  - Serilog__File__Path=logs/landalf-.log
  - Serilog__File__RollingInterval=Day
  - Serilog__File__RetainedFileCountLimit=14
```

#### Database
- **Type**: SQLite
- **Location**: `LANdalf_Data/landalf.db`
- **Auto-created**: Yes, on first run
- **Migrations**: Applied automatically on startup

### UI Configuration

The UI calls the API on its own address, so it needs no API URL. In Docker, set the port with `NGINX_PORT`.

---

## Troubleshooting

### Docker Issues

#### Problem: Port Already in Use
```
Error: bind: address already in use
```

**Solution**: Change ports in `docker-compose.yaml`
```yaml
services:
  api:
    environment:
      - Cors__FrontendUrl=http://localhost:8081
  ui:
    environment:
      - NGINX_PORT=8081
```

The API port (5000) is fixed in the nginx configuration of the UI image.

#### Problem: Containers Won't Start
```bash
# Check logs
docker compose logs api
docker compose logs ui

# Full rebuild
docker compose down -v
docker compose up -d --build
```

#### Problem: Database Locked
```bash
# SQLite can lock if multiple processes access it
# Solution: Ensure only one container is running
docker compose ps
```

---

### Manual Setup Issues

#### Problem: Build Fails
```bash
# Clean and rebuild
dotnet clean LANdalf.slnx
dotnet build LANdalf.slnx
```

#### Problem: Dependencies Not Found
```bash
# Restore NuGet packages
dotnet restore LANdalf.slnx
dotnet build
```

#### Problem: API Won't Start
```
Error: ASPNETCORE_ENVIRONMENT not set
```

**Solution**: Set environment
```bash
# PowerShell
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/API/API.csproj

# Bash
export ASPNETCORE_ENVIRONMENT=Development
dotnet run --project src/API/API.csproj
```

#### Problem: "Cross-origin request rejected" (403)

The API only accepts changes from the address the UI is opened with. This fails if a reverse proxy in front of the UI replaces the `Host` header.

**Solution**: Let the proxy forward the original `Host` header, or set `Cors__FrontendUrl` on the API to the address shown in the browser, for example `https://landalf.example.com`.

---

### Network Issues

#### Problem: Cannot Add Devices
```
Error: Invalid MAC Address
```

**Solution**: MAC address must be in format: `AA:BB:CC:DD:EE:FF` or `AA-BB-CC-DD-EE-FF`

#### Problem: Devices Won't Wake
1. **Check Device BIOS**
   - Enable "Wake-on-LAN" in network adapter settings
   - May be under "Power Management" or "Advanced" tab

2. **Check Network**
   - Device must be on same subnet
   - Broadcast address must be correct
   - Router may block magic packets

3. **Debug WoL**
   ```bash
   # On Linux/Mac, test with wakeonlan tool
   brew install wakeonlan
   wakeonlan -i 192.168.1.255 AA:BB:CC:DD:EE:FF
   ```

---

## Platform-Specific Notes

### Windows
- ✅ Docker Desktop: UI/API supported; WoL via Docker host networking is limited/experimental (see **Host Network Mode** above)
- ✅ Manual setup: Full support (recommended for reliable WoL)
- Note: Windows Firewall may block ports—add exceptions for LANdalf services. Docker Desktop host networking is opt-in and may not reliably support WoL broadcasts.

### Linux (Ubuntu/Debian)
```bash
# Install dependencies
sudo apt-get update
sudo apt-get install -y dotnet-sdk-10.0 docker.io docker-compose

# Run Docker without sudo
sudo usermod -aG docker $USER
newgrp docker
```

### macOS
```bash
# Install via Homebrew
brew install dotnet docker docker-compose

# Start Docker Desktop for Docker support
open /Applications/Docker.app
```

---

## Upgrading

### Docker
```bash
# Pull latest image
docker compose pull
docker compose down
docker compose up -d
```

### Manual Installation
```bash
git pull origin main
dotnet clean LANdalf.slnx
dotnet build LANdalf.slnx
# Restart API & UI services
```

---

## Support

- 📖 [Main Documentation](../README.md)
- 🏗️ [Architecture Guide](../ARCHITECTURE.md)
- 🐛 [Report Issues](https://github.com/renedierking/LANdalf/issues)

