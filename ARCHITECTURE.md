# LANdalf Architecture

## Overview

LANdalf is a full-stack web application built with .NET 10.0, using a REST API backend with a Svelte frontend. The application is containerized with Docker for easy deployment.

```
┌─────────────────────────────────────────────────────────┐
│                   Client Browser                         │
├─────────────────────────────────────────────────────────┤
│                                                           │
│  ┌──────────────────────────────────────────────────┐   │
│  │  Svelte Frontend (static SPA, served by nginx)  │   │
│  │  • SvelteKit, Tailwind CSS                      │   │
│  │  • REST client (fetch)                          │   │
│  │  • Live updates (SignalR)                       │   │
│  └──────────────────────────────────────────────────┘   │
│                         ↑ HTTPS                          │
│                         ↓                                │
├─────────────────────────────────────────────────────────┤
│                  ASP.NET Core 10.0                       │
│                                                           │
│  ┌──────────────────────────────────────────────────┐   │
│  │  Minimal API Endpoints (/api/v1/...)           │   │
│  │  • Device Management (CRUD)                    │   │
│  │  • WoL Operations                              │   │
│  │  • OpenAPI/Swagger Documentation               │   │
│  └──────────────────────────────────────────────────┘   │
│                         ↓                                │
│  ┌──────────────────────────────────────────────────┐   │
│  │  Service Layer                                   │   │
│  │  • WakeOnLanService (WoL magic packets)        │   │
│  │  • PcDeviceHandler (Business logic)            │   │
│  │  • AppDbService (Data access)                  │   │
│  └──────────────────────────────────────────────────┘   │
│                         ↓                                │
│  ┌──────────────────────────────────────────────────┐   │
│  │  Data Layer (Entity Framework Core)            │   │
│  │  • AppDbContext                                │   │
│  │  • Models & DTOs                               │   │
│  │  • Database Migrations                         │   │
│  └──────────────────────────────────────────────────┘   │
│                         ↓                                │
├─────────────────────────────────────────────────────────┤
│                   SQLite Database                        │
│          (LANdalf_Data/landalf.db)                       │
└─────────────────────────────────────────────────────────┘
```

---

## Project Structure

### Source Code (`/src`)

#### **API Project** (`/src/API`)
The ASP.NET Core Web API providing RESTful endpoints for device management and WoL operations.

- **Program.cs**: Application startup, service registration, middleware configuration
- **Data/**: Database context and configuration
  - `AppDbContext.cs`: EF Core DbContext
- **Models/**: Domain entities
  - `PcDevice.cs`: Device model
- **DTOs/**: Data Transfer Objects for API contracts
  - `PcDeviceDTO.cs`: Device API contract
  - `PcCreateDto.cs`: Device creation contract
- **Services/**: Business logic
  - `IAppDbService.cs`, `AppDbService.cs`: Data access layer
  - `WakeOnLanService.cs`: WoL magic packet generation and sending
- **Handler/**: Request handlers
  - `PcDeviceHandler.cs`: Device business logic
- **Extensions/**: Utility extensions
  - `DtoExtensions.cs`: DTO mapping helpers
- **Migrations/**: EF Core database migrations
  - Auto-generated from model changes

#### **UI Project** (`/src/UI`)
The SvelteKit application providing the user interface. It is built to static files; nginx serves them and forwards `/api` and `/hubs` to the API.

- **src/routes/**: Pages (`+page.svelte`: devices, `schedules/+page.svelte`: schedules) and the shared layout
- **src/lib/components/**: Device switch and dialogs
- **src/lib/**: Logic without UI
  - `api.ts`: REST client, `types.ts`: API contracts (keep in step with `src/API/DTOs`)
  - `hub.ts`: SignalR connection that keeps reconnecting
  - `time.ts`: Conversion between local time and the UTC times and weekdays of the API
  - `validation.ts`: Form validation
- **static/**: Files served as they are
  - `service-worker.js`: Removes the service worker of the former Blazor app. Keep it at this path.
- **vite.config.ts**: Build, content security policy, development proxy

#### **Test Projects** (`/test`)
- **API.Tests**: API unit tests

UI tests are next to the code in `src/UI/src/lib/*.test.ts`.

---

## Key Technologies

### Backend
- **Framework**: ASP.NET Core 10.0
- **Database**: Entity Framework Core with SQLite
- **API Documentation**: OpenAPI/Swagger with Scalar
- **API Versioning**: Asp.Versioning v8+

### Frontend
- **Framework**: Svelte 5 with SvelteKit (static adapter), TypeScript
- **Styling**: Tailwind CSS with theme variables in `layout.css`
- **Live Updates**: `@microsoft/signalr`

### DevOps
- **Containerization**: Docker & Docker Compose
- **Build**: .NET CLI, Vite
- **Testing**: xUnit & Vitest
- **CI/CD**: GitHub Actions

---

## Data Flow

### Device Wake Flow
```
1. User clicks "Wake" button
   ↓
2. UI calls LANdalfApiService.WakePcDeviceAsync(deviceId)
   ↓
3. API endpoint: POST /api/v1/pc-devices/{id}/wake
   ↓
4. PcDeviceHandler retrieves device from database
   ↓
5. WakeOnLanService.Wake() is called with:
   - MAC address
   - Broadcast address (or auto-detected)
   ↓
6. Magic packet is generated and sent via UDP:
   - Port 7 or 9 (configurable)
   - Broadcast or unicast (configurable)
   ↓
7. Response returned to UI
   ↓
8. UI updates status
```

### Device Management Flow
```
GET /api/v1/pc-devices
   ↓
API endpoint retrieves all devices
   ↓
AppDbService queries database
   ↓
Results mapped to DTOs
   ↓
Returned as JSON to UI
   ↓
UI renders device list
```

---

## Database Schema

### PcDevice Table
```sql
CREATE TABLE PcDevices (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    MacAddress TEXT NOT NULL UNIQUE,
    IpAddress TEXT,
    BroadcastAddress TEXT,
    Description TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    LastModified DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

---

## Configuration

### Environment Variables

#### API
- `Cors:FrontendUrl`: CORS policy URL (default: `https://localhost:7052`)
- `ASPNETCORE_ENVIRONMENT`: Environment (Development/Production)

#### UI
- `NGINX_PORT`: Port of the UI container (default: `80`)

### Configuration Files
- **API**: `src/API/appsettings.json` + `appsettings.Development.json`

---

## Security Considerations

### Current Implementation
- ℹ️ HTTPS needs your own reverse proxy in front of the UI
- ✅ CORS policy limiting frontend origin
- ✅ No hardcoded secrets
- ✅ Input validation on API layer
- ✅ Origin check for write requests and SignalR (`OriginGuard`)
- ✅ Rate limiting per client IP
- ✅ API bound to loopback in Docker, reachable only through nginx
- ✅ Error messages sanitized (no exception details in production)

### Future Enhancements
- 🔄 Authentication & Authorization (see [Roadmap](ROADMAP.md))
- 🔄 Audit logging for device wake events
- 🔄 API token support

---

## Deployment Architecture

### Docker Compose Stack
```yaml
services:
  landalf-api:
    - Container with ASP.NET Core API
    - Listens on 127.0.0.1:5000
    - SQLite database volume

  landalf-ui:
    - Nginx reverse proxy
    - Serves the static frontend
    - Routes API and SignalR requests to landalf-api

Ports:
  80: UI (via nginx, configurable with NGINX_PORT)
  5000: API (loopback only)
```

### All-in-One Image
The `Dockerfile` in the repository root copies the static files of the UI image into the `wwwroot` folder of the API image. If that folder has an `index.html`, the API serves the UI itself (`UiHosting`), with the same headers as `src/UI/nginx.conf`. Default port: 8080. The compose file is `all-in-one/compose.yml`.

### Database Volume
- Path: `LANdalf_Data/landalf.db`
- Persisted between container restarts

---

## Extension Points

### Adding New Endpoints
1. Create handler method in `/src/API/Handler`
2. Map endpoint in `Program.cs`
3. Add OpenAPI documentation with summary/description
4. Add the call to `src/UI/src/lib/api.ts` and its types to `types.ts`

### Customizing UI
1. Edit pages in `src/UI/src/routes` or components in `src/UI/src/lib/components`
2. Use the theme colors and shared classes (`btn-pri`, `field`, ...) from `src/UI/src/routes/layout.css`

### Adding Database Models
1. Create model in `/src/API/Models`
2. Add DbSet to `AppDbContext`
3. Create migration: `dotnet ef migrations add MigrationName`
4. Update services accordingly

---

## Testing Strategy

### Unit Tests
- **API Tests**: Service layer and handler logic
- **UI Tests**: Time conversion and validation with Vitest

### Running Tests
```bash
dotnet test                     # API
npm --prefix src/UI test        # UI
npm --prefix src/UI run check   # UI type check
```

### Coverage
Tests focus on:
- Device CRUD operations
- WoL service logic
- API endpoint contracts
- Time zone handling of schedules

---

## Performance Considerations

### Current Optimizations
- SQLite for lightweight data storage
- Minimal API endpoints (low overhead)
- Small static frontend, cached by content hash

### Potential Improvements
- Add caching layer for device queries
- Implement database indexing on MAC address
- Lazy-load device lists

---

## Development Workflow

```
1. Clone repository
2. dotnet restore, npm --prefix src/UI ci
3. dotnet build
4. Run the API and UI tests
5. Make changes
6. Run affected tests
7. dotnet format (code formatting)
8. Create pull request
9. CI/CD pipeline validates
10. Merge and deploy
```

---

## Useful Resources

- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Svelte Documentation](https://svelte.dev/docs)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Tailwind CSS](https://tailwindcss.com/docs)
- [Wake-on-LAN Technical Details](https://en.wikipedia.org/wiki/Wake-on-LAN)

