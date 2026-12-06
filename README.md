# NexusManagement

A multi-layer management system starter built with .NET 8, Blazor WebAssembly, ASP.NET Core Web API, EF Core, SQL Server, ASP.NET Core Identity, JWT and SignalR.

## Solution structure

- `NexusManagement.Domain` — entities and enums
- `NexusManagement.Application` — DTOs, contracts and service interfaces
- `NexusManagement.Infrastructure` — EF Core, Identity, repositories and services
- `NexusManagement.API` — REST API, JWT authentication, authorization, SignalR hubs
- `NexusManagement.Client` — Blazor WebAssembly UI

## Requirements

- .NET SDK 8.0
- SQL Server (LocalDB, SQL Server Express, Developer or hosted SQL Server)
- Visual Studio 2022 / Rider / VS Code

## Configure

1. Open `NexusManagement.sln`.
2. Update `NexusManagement.API/appsettings.json`:
   - `ConnectionStrings:DefaultConnection`
   - `Jwt:Key` with a long random secret (at least 32 bytes).
3. From the solution directory run:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project NexusManagement.Infrastructure --startup-project NexusManagement.API
dotnet ef database update --project NexusManagement.Infrastructure --startup-project NexusManagement.API
```

4. Start the API:

```bash
dotnet run --project NexusManagement.API
```

5. In another terminal start the Blazor client:

```bash
dotnet run --project NexusManagement.Client
```

The API Swagger page is available at `https://localhost:7001/swagger` (actual port may differ; check API console output). The client is configured for `https://localhost:7001`; update `wwwroot/appsettings.json` if your API uses another URL.

## Initial administrator

For safety, the app does **not** ship with a hard-coded production password. Create the first user through `/api/auth/register`, then promote that account to Admin directly in a controlled development database, or implement a one-time bootstrap secret before deployment.

Example SQL after registering the first account:

```sql
-- Find the user's Id:
SELECT Id, Email FROM AspNetUsers;

-- Find the Admin role Id:
SELECT Id, Name FROM AspNetRoles WHERE Name = 'Admin';

-- Add membership (replace values):
INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES ('USER_ID', 'ADMIN_ROLE_ID');
```

The role records are seeded automatically when the API starts.

## Main API endpoints

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/users` (Admin/Moderator)
- `GET /api/projects`
- `POST /api/projects` (Admin/Moderator)
- `GET /api/tasks`
- `POST /api/tasks` (Admin/Moderator)
- `GET /api/notifications` (authenticated)
- SignalR hubs: `/hubs/notifications`, `/hubs/chat`

## Security notes before production

This is a complete runnable foundation, not a security audit. Before public deployment:
- use HTTPS only and store JWT secrets in environment variables / Secret Manager;
- implement refresh-token rotation and revocation if long-lived sessions are required;
- add rate limiting, email confirmation, password reset and account lockout policies;
- add pagination and stricter tenant/ownership rules for your business requirements;
- configure exact production CORS origins;
- use migrations in deployment rather than `EnsureCreated`;
- add automated tests and monitoring.
