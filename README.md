# Task Management System

ASP.NET Core 8, Clean Architecture, EF Core (SQL Server), Repository + Service pattern.
**MVC views consume the Web API endpoints** (the MVC controller calls `/api/tasks` through a typed `HttpClient`).

## Solution structure

| Project | Layer | Contains |
|---|---|---|
| `TaskManagement.Core` | Core | `TaskItem` entity, `ITaskRepository`, `ITaskService`, DTOs, exceptions. No dependencies. |
| `TaskManagement.Infrastructure` | Infrastructure | `AppDbContext`, `TaskItemConfiguration` (max lengths, CreatedAt default), `TaskRepository`, DI registration. |
| `TaskManagement.Service` | Service | `TaskService`: business logic + validation (e.g. DueDate must be in the future), uses the repository. |
| `TaskManagement.Web` | API + MVC | `TasksApiController` (REST API), `TasksController` + Views (MVC), Swagger, DI setup, exception middleware. |
| `TaskManagement.Tests` | Tests (bonus) | xUnit tests for repository methods (EF Core InMemory) and service validation. |

Dependencies: `Web -> Service, Infrastructure -> Core` (Core depends on nothing).

## Run

```bash
dotnet restore
dotnet run --project src/TaskManagement.Web --launch-profile https
```

- MVC UI: `https://localhost:7002/`
- Swagger: `https://localhost:7002/swagger`

The database `TaskManagementDb` is created automatically on LocalDB. Change `ConnectionStrings:DefaultConnection` in `src/TaskManagement.Web/appsettings.json` to use another SQL Server.

Migrations instead of `EnsureCreated()` (remove that line in `Program.cs` first):

```bash
dotnet ef migrations add InitialCreate -p src/TaskManagement.Infrastructure -s src/TaskManagement.Web
dotnet ef database update -p src/TaskManagement.Infrastructure -s src/TaskManagement.Web
```

## Tests

```bash
dotnet test
```

## API endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/tasks?isCompleted=true&sortByDueDate=true` | List tasks. Both query params are optional (filter by status, sort by DueDate). |
| GET | `/api/tasks/{id}` | Get a task by id (404 if missing). |
| POST | `/api/tasks` | Create. DueDate, if supplied, must be in the future (400 otherwise). |
| PUT | `/api/tasks/{id}` | Update (404 if missing). |
| DELETE | `/api/tasks/{id}` | Delete (204, or 404 if missing). |

Request body for POST/PUT:

```json
{
  "title": "Prepare demo",
  "description": "Optional text",
  "isCompleted": false,
  "dueDate": "2030-01-01T10:00:00"
}
```

## Business rules and notes

- `Title`: required, max 100. `Description`: max 500 (enforced in EF configuration, DTO attributes and the service).
- `CreatedAt` defaults to the current UTC date (`GETUTCDATE()` in the database and set by the service).
- `DueDate` is optional. On create it must be in the future. On update the rule applies only if the due date is changed, so an overdue task can still be edited or marked completed.
- Sorting by DueDate puts tasks without a due date last.
- The entity is named `TaskItem` (the assessment writes `Taskitem`).
- The MVC controller never touches the database; it only calls the API endpoints, so the views and any other client share the same validation and business logic.
