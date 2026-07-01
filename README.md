# Inventory Management System API

Inventory Management System is a backend-only ASP.NET Core Web API for managing users, suppliers, products, orders, and reporting in a SQL Server database. The API is built with clean layered architecture, repository pattern, JWT authentication, RBAC, and Swagger UI for testing.

## Features

- CRUD for users, suppliers, products, and orders
- JWT authentication with roles: Admin, Manager, Employee
- Repository and service layers
- EF Core code-first data access
- SQL Server stored procedure reporting
- Global exception middleware
- Consistent API response wrappers
- FluentValidation-based request validation
- Swagger UI with XML comments
- Seed data for development

## Tech Stack

- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- SQL Server / LocalDB
- JWT Bearer Authentication
- AutoMapper
- FluentValidation
- Swashbuckle Swagger UI

## Architecture

The project follows a layered structure:

- Controllers: HTTP endpoints only
- Services: business rules and orchestration
- Repositories: EF Core queries and stored procedure calls
- Data: DbContext and entity configuration
- DTOs: request and response contracts
- Middleware: global exception handling
- Mappings: AutoMapper profiles
- Validators: FluentValidation rules

## Folder Structure

```text
IMS/
├── Controllers
├── Configurations
├── Data
├── DTOs
├── Helpers
├── Interfaces
├── Mappings
├── Middleware
├── Models
├── Repositories
├── Services
├── StoredProcedures
├── Validators
└── Program.cs
```

## Installation

1. Install .NET 10 SDK.
2. Install SQL Server LocalDB or SQL Server.
3. Update the connection string in `appsettings.json` if needed.
4. Restore packages and build the project.

```powershell
cd "d:\ASP .NET\IMS"
dotnet restore
dotnet build
```

## Database Setup

The app uses EF Core code-first migrations. On first run, the application calls `MigrateAsync()` and seeds initial data.

Default connection string:

```json
Server=(localdb)\\MSSQLLocalDB;Database=IMSDb;Trusted_Connection=True;TrustServerCertificate=True
```

## Migrations

Create the initial migration after the first model changes:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Running the Project

```powershell
cd "d:\ASP .NET\IMS"
dotnet run
```

## Swagger URL

When running locally, open:

- `https://localhost:<port>/swagger`

## Authentication

Login with:

- `POST /api/auth/login`

Seed users:

- `admin@ims.local` / `Admin@123`
- `manager@ims.local` / `Manager@123`
- `employee@ims.local` / `Employee@123`

Use the JWT token returned by login in Swagger Authorize.

## API List

- `GET /api/users`
- `GET /api/users/{id}`
- `POST /api/users`
- `PUT /api/users/{id}`
- `DELETE /api/users/{id}`
- `GET /api/suppliers`
- `GET /api/suppliers/{id}`
- `POST /api/suppliers`
- `PUT /api/suppliers/{id}`
- `DELETE /api/suppliers/{id}`
- `GET /api/products`
- `GET /api/products/{id}`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`
- `GET /api/orders`
- `GET /api/orders/{id}`
- `POST /api/orders`
- `PUT /api/orders/{id}`
- `DELETE /api/orders/{id}`
- `GET /api/reports/supplier-orders`

## Future Improvements

- Add xUnit integration tests
- Add refresh tokens
- Add pagination and filtering
- Add audit logging
- Add soft delete support
- Add background jobs for reporting exports

## Response Format

All endpoints return a wrapped response shape:

```json
{
  "success": true,
  "message": "...",
  "data": {}
}
```

Errors use the same structure with `success: false` and an `errors` array.
