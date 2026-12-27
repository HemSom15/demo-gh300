# Employees API

An ASP.NET Core 11 Web API for managing employees. It uses Entity Framework Core and SQLite, applies EF Core migrations at startup, validates incoming requests, and exposes Swagger UI in Development.

## Requirements

- .NET 11 SDK

## Run locally

```sh
dotnet restore Employees.sln
dotnet run --project demo-gh300.csproj
```

The API uses `employees.db` in the working directory by default and applies pending migrations on startup. The HTTP launch profile listens on `http://localhost:5007`.

- Swagger UI: `http://localhost:5007/swagger`
- Health check: `http://localhost:5007/health`

Configure the database with the `ConnectionStrings__Employees` environment variable, for example:

```sh
ConnectionStrings__Employees="Data Source=/var/lib/employees/employees.db;Cache=Shared;Default Timeout=10" dotnet run --project demo-gh300.csproj
```

## API

All employee routes are under `/api/employees`.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/employees?page=1&pageSize=25&search=jane` | List employees, optionally searching name and email |
| `GET` | `/api/employees/{id}` | Get one employee |
| `POST` | `/api/employees` | Create an employee |
| `PUT` | `/api/employees/{id}` | Replace an employee |
| `DELETE` | `/api/employees/{id}` | Delete an employee |

List page sizes range from 1 to 100. Email addresses are normalized and unique. Invalid requests return validation problem details; duplicate emails return `409 Conflict`; missing employees return `404 Not Found`.

Example create request:

```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane.doe@example.com",
  "department": "Engineering",
  "jobTitle": "Software Engineer",
  "hireDate": "2024-01-15"
}
```

## Tests

```sh
dotnet test Employees.sln
```

The integration tests exercise the CRUD endpoints, validation, uniqueness, Swagger document, and database health check using isolated SQLite databases.

## Docker

```sh
docker build -t employees-api .
docker run --rm -p 8080:8080 -v employees-data:/data employees-api
```

The container listens on port 8080 and stores its SQLite database under `/data`. Protect that volume with appropriate backup and access controls.

## CI and operations

GitHub Actions restores, builds, and tests the solution on pushes and pull requests. ASP.NET Core's structured logging providers are enabled by default; employee write operations are logged by ID without logging personal data. `/health` checks database connectivity.

Swagger UI is enabled in Development only. This sample does not implement authentication or authorization; put it behind an authenticated, access-controlled boundary before exposing employee data in production.
