# Architecture Overview

## Layered Architecture

The backend uses a standard layered design.

```text
HTTP Request
    |
    v
Controller
    |
    v
Service Layer
    |
    v
Repository Layer
    |
    v
Entity Framework Core / SQL Server
```

Each layer has a clear responsibility:

- Controllers manage HTTP input and output
- Services implement business rules and workflow
- Repositories hide persistence details
- EF Core maps objects to SQL Server tables

## Request Flow

1. Swagger UI sends a request to an API endpoint.
2. ASP.NET Core routes the request to the controller.
3. FluentValidation validates the request DTO.
4. The controller forwards the request to a service.
5. The service validates business rules and coordinates repositories.
6. Repositories query or mutate the database using EF Core.
7. The service maps entities to response DTOs.
8. The controller returns the standard response envelope.

## Dependency Injection

`Program.cs` registers:

- DbContext
- repositories
- services
- AutoMapper
- JWT authentication
- password hasher
- validators
- Swagger configuration

This keeps the application testable and avoids manual object creation.

## Repository Pattern

Repositories provide data access for each aggregate or feature area.

- `UserRepository`
- `SupplierRepository`
- `ProductRepository`
- `OrderRepository`
- `ReportingRepository`

Repositories handle:

- EF Core reads and writes
- includes and no-tracking queries
- stored procedure execution for reports

## Service Layer

Services are the business boundary.

- `AuthService` authenticates users and creates JWT tokens
- `UserService` manages user CRUD and password hashing
- `SupplierService` manages supplier CRUD and uniqueness checks
- `ProductService` validates supplier existence and product integrity
- `OrderService` handles inventory checks, total calculations, and transaction rollback/restore logic
- `ReportingService` exposes the stored-procedure-backed report

## DTO Mapping

AutoMapper maps between entities and DTOs.

```text
Entity -> Response DTO
Create DTO -> Entity
Update DTO -> Entity
```

This prevents entity leakage and keeps API contracts stable.

## Middleware

A global exception middleware wraps the request pipeline.

```text
Request -> Middleware -> Controller -> Service -> Repository
                      <- Error response on exception
```

It returns a consistent error envelope with the correct HTTP status code.

## Exception Handling

The system uses a small exception model:

- `NotFoundException` for 404
- `ConflictException` for 409
- `UnauthorizedAccessException` for 401
- `ValidationException` for 400
- unhandled exceptions for 500

## Authentication Flow

```text
POST /api/auth/login
    -> AuthService
    -> User lookup
    -> Password verification
    -> TokenService
    -> JWT response
```

JWT includes:

- user id
- email
- full name
- role

## Authorization Flow

Role-based authorization is applied at controller level.

- Admin can delete resources
- Manager can manage most catalog data
- Employee can create orders

Swagger requires the bearer token once the user logs in.

## Swagger Flow

Swagger UI is the primary testing surface.

- XML comments are included when available
- Swagger documents the response envelopes
- JWT bearer authentication is configured in Swagger

## Order Processing Flow

```text
Create Order Request
    -> validate user exists
    -> validate items
    -> load products
    -> check stock
    -> reduce quantity in stock
    -> calculate line totals
    -> calculate order total
    -> save order and items in a transaction
```

On update or delete, previous stock is restored before the new state is saved.

## Reporting Flow

```text
GET /api/reports/supplier-orders
    -> ReportingService
    -> ReportingRepository
    -> dbo.sp_GetSupplierOrderReport
    -> mapped DTO response
```

The report is intentionally SQL-driven to satisfy the stored procedure requirement.

## Design Notes

- Controllers stay thin and should never contain business logic
- Services are the only place where business rules should be enforced
- Repositories should not know about HTTP concerns
- Response envelopes should remain consistent across the API
