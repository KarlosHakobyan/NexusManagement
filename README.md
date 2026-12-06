# NexusManagement

**NexusManagement** is a multi-layer task and project management platform built with **.NET 8, ASP.NET Core Web API, Blazor WebAssembly, Entity Framework Core, SQL Server, ASP.NET Core Identity, JWT Authentication, and SignalR**.

The application provides a centralized workspace for managing projects, assigning tasks, tracking progress, collaborating with team members, and controlling user access through role-based permissions.

---

## Overview

NexusManagement is designed around a structured project management workflow with separate permissions for administrators, moderators, and regular users.

The platform includes a Kanban-style task board, task review workflow, user administration, notifications, and real-time team communication.

## Features

### Project Management
- Create and manage projects.
- Assign project ownership.
- Organize tasks within projects.
- Track project-related activity.

### Task Management
- Create, edit, assign, and manage tasks.
- Set task priorities and deadlines.
- Organize tasks using a Kanban board.
- Drag and drop tasks between workflow columns.
- View task details, comments, and activity history.
- Track task assignments and review progress.

### Task Workflow

Tasks follow a structured workflow:

| Status | Description |
|---|---|
| To Do | Tasks waiting to be started |
| In Progress | Tasks currently being worked on |
| In Review | Tasks submitted for administrative review |
| Changes Requested | Tasks returned for additional work |
| Done | Tasks approved and completed |

The workflow includes submission, review, approval, and revision actions with role-based authorization.

### User Management
- View registered users.
- Manage user roles.
- Block and unblock accounts.
- View user details.
- Delete users with appropriate permission checks.

### Collaboration
- Task comments and discussion.
- Task activity history.
- Notifications.
- Real-time team chat using SignalR.

### Authentication & Authorization
- User registration and login.
- JWT-based authentication.
- ASP.NET Core Identity.
- Role-based access control.
- Protected API endpoints.

### Interface
- Blazor WebAssembly client.
- Light and Dark themes.
- Responsive dashboard layout.
- Kanban-style workspace.
- User management interface.

---

## User Roles

NexusManagement uses three primary roles:

| Role | Permissions |
|---|---|
| Admin | Full system administration, user management, task management, review and approval |
| Moderator | Project and task management, task assignment and administrative operations permitted by the application |
| Customer | Access to assigned tasks, task progress updates, comments and review submission |

Authorization rules are enforced through the API, not only through the user interface.

---

## Technology Stack

### Backend
- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity
- JWT Authentication
- SignalR

### Frontend
- Blazor WebAssembly
- Razor Components
- HTML5
- CSS3

### Database
- Microsoft SQL Server
- Entity Framework Core Migrations

### Architecture
- Multi-Layer Architecture
- Dependency Injection
- Repository / Service patterns
- DTO-based API communication
- Role-based authorization

---

## Solution Structure

```text
NexusManagement/
│
├── NexusManagement.Domain/
│   ├── Entities/
│   └── Enums/
│
├── NexusManagement.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Contracts/
│
├── NexusManagement.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   ├── Services/
│   └── Identity/
│
├── NexusManagement.API/
│   ├── Controllers/
│   ├── Hubs/
│   ├── Middleware/
│   ├── Configuration/
│   └── Program.cs
│
├── NexusManagement.Client/
│   ├── Pages/
│   ├── Layout/
│   ├── Services/
│   ├── Shared/
│   └── wwwroot/
│
└── NexusManagement.sln
```

### Layer Responsibilities

**Domain**
- Core business entities.
- Domain enums.
- Business-related models.

**Application**
- Data Transfer Objects (DTOs).
- Service interfaces.
- Application contracts.

**Infrastructure**
- Entity Framework Core implementation.
- Database context and configurations.
- Repositories and services.
- Identity integration.

**API**
- REST API controllers.
- JWT authentication.
- Authorization policies.
- SignalR hubs.
- Application configuration.

**Client**
- Blazor WebAssembly user interface.
- Dashboard and workspace pages.
- API communication.
- Authentication state.
- Theme management.

---

## Requirements

Before running the project, make sure you have:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Microsoft SQL Server, SQL Server Express, or LocalDB
- Visual Studio 2022, JetBrains Rider, or Visual Studio Code
- Entity Framework Core CLI tools

---

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd NexusManagement
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the database

Open:

`NexusManagement.API/appsettings.json`

Configure your database connection:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=NexusManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Update the connection string according to your SQL Server environment.

### 4. Configure JWT authentication

Configure the JWT settings using User Secrets or environment variables.

Example development configuration:

```json
{
  "Jwt": {
    "Issuer": "NexusManagement",
    "Audience": "NexusManagement.Client",
    "Key": "YOUR_SECURE_RANDOM_SECRET_KEY"
  }
}
```

Use a cryptographically secure secret of at least 32 bytes. Never commit production secrets to source control.

### 5. Install Entity Framework Core tools

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

If the tool is already installed:

```bash
dotnet tool update --global dotnet-ef --version 8.0.11
```

### 6. Apply database migrations

```bash
dotnet ef database update --project NexusManagement.Infrastructure --startup-project NexusManagement.API
```

If you are setting up a fresh development database and no migrations exist, create the initial migration first:

```bash
dotnet ef migrations add InitialCreate --project NexusManagement.Infrastructure --startup-project NexusManagement.API
```

### 7. Configure the API URL

Open:

`NexusManagement.Client/wwwroot/appsettings.json`

Set the API base URL:

```json
{
  "ApiBaseUrl": "https://localhost:7001/"
}
```

Adjust the URL if your API uses a different port.

### 8. Run the application

Start the API:

```bash
dotnet run --project NexusManagement.API
```

In a separate terminal, start the Blazor client:

```bash
dotnet run --project NexusManagement.Client
```

---

## API Documentation

When the API is running, Swagger UI is available at:

```text
https://localhost:7001/swagger
```

The actual URL may differ depending on your launch configuration.

### Main API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Authenticate a user |
| GET | `/api/users` | Retrieve users |
| GET | `/api/projects` | Retrieve projects |
| POST | `/api/projects` | Create a project |
| GET | `/api/tasks` | Retrieve tasks |
| POST | `/api/tasks` | Create a task |
| GET | `/api/notifications` | Retrieve notifications |

Additional task workflow, user administration, and collaboration endpoints are available through the API controllers.

### SignalR Hubs

```text
/hubs/notifications
/hubs/chat
```

---

## Initial Administrator Setup

The application does not include a hard-coded administrator account or default production password.

To create the first administrator:

1. Start the API.
2. Register a user through `/api/auth/register`.
3. Locate the registered user in `AspNetUsers`.
4. Locate the Admin role in `AspNetRoles`.
5. Assign the user to the Admin role in a controlled development database.

Example SQL:

```sql
DECLARE @UserId NVARCHAR(450) = 'YOUR_USER_ID';
DECLARE @AdminRoleId NVARCHAR(450);

SELECT @AdminRoleId = Id
FROM AspNetRoles
WHERE Name = 'Admin';

IF @AdminRoleId IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM AspNetUserRoles
    WHERE UserId = @UserId
      AND RoleId = @AdminRoleId
)
BEGIN
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@UserId, @AdminRoleId);
END;
```

Replace `YOUR_USER_ID` with the actual user ID.

Role records are seeded automatically when the API starts.

---

## Development Notes

- Keep business logic in the appropriate application and infrastructure layers.
- Use DTOs for API request and response models.
- Use Entity Framework Core migrations for database schema changes.
- Keep authorization checks on the server side.
- Do not expose sensitive configuration values in the frontend.
- Test workflow transitions with different user roles.
- Use development-specific configuration for local environments.

---

## Security Considerations

Before deploying to production:

- Use HTTPS exclusively.
- Store JWT secrets in environment variables or a secure secret manager.
- Never commit passwords, connection strings containing credentials, or signing keys.
- Configure exact CORS origins.
- Implement refresh-token rotation and revocation if required.
- Add rate limiting and account security policies.
- Configure email confirmation and password recovery.
- Review authorization and resource ownership rules.
- Use database migrations during deployment.
- Add automated tests, logging, and monitoring.

---

## Project Status

NexusManagement is an actively developed project.

The platform is being expanded with additional task management capabilities, user administration, collaboration features, and interface improvements.

---

## License

Add your preferred license before distributing or publishing the project.

## Author
Karlos Hakobyan
