# AGENT.md

This file is the operating guide for future AI coding agents working on the Inventory Management System backend.

## Project Goal

Build and maintain a production-style ASP.NET Core Web API for inventory management with clean architecture, SQL Server, JWT authentication, RBAC, and Swagger testing.

## Folder Responsibilities

- `Controllers`: HTTP endpoints only, no business logic
- `Services`: business rules, orchestration, and transaction flow
- `Repositories`: EF Core queries and stored procedure access
- `Interfaces`: contracts for repositories and services
- `Models`: persistence entities
- `DTOs`: request and response contracts only
- `Data`: `DbContext`, migrations, and entity configuration entry point
- `Middleware`: global exception handling and request pipeline behavior
- `Mappings`: AutoMapper profiles
- `Validators`: FluentValidation rules
- `StoredProcedures`: SQL scripts used by reporting features
- `Helpers`: shared response and exception types

## Coding Standards

- Use async/await everywhere database or I/O work is performed
- Prefer cancellation tokens on public async methods
- Keep controllers thin
- Keep services focused on one business capability
- Never expose EF entities from API responses
- Use consistent API wrappers for success and error responses
- Use nullable reference types and avoid null-unsafe code paths
- Prefer explicit, descriptive naming over abbreviations

## Naming Conventions

- Controllers end with `Controller`
- Services end with `Service`
- Repositories end with `Repository`
- DTOs end with `Dto`
- Validators end with `Validator`
- Entity configuration classes end with `Configuration`
- Reports use `ReportDto` or `ReportResult`

## Repository Pattern Rules

- Repositories handle persistence only
- Do not place business rules in repositories
- Use repositories for EF Core reads/writes and stored procedure execution
- Keep query methods intent-specific rather than generic where practical

## Service Rules

- Services enforce business rules and validation that depends on data
- Order processing must remain transactional
- Stock checks must happen before inventory is reduced
- Reversals must restore inventory on order update/delete
- Throw domain exceptions for not found and conflict cases

## DTO Rules

- Use separate create, update, and response DTOs
- Never return entities directly
- Keep response DTOs shaped for API consumers
- Use nested DTOs for order item payloads and responses

## Validation Rules

- Validate requests with FluentValidation
- Age must be greater than 18 for users
- Email and phone format rules must be enforced
- Product price must be greater than zero
- Product quantity must be zero or greater
- Order quantity must be greater than zero
- Order item lists must not be empty

## Error Handling Rules

- All unhandled exceptions must flow through the global middleware
- Return a consistent error envelope with `success`, `message`, and `errors`
- Use 404 for missing resources
- Use 409 for duplicate data violations
- Use 400 for validation failures
- Use 401 for authentication failures
- Use 403 for authorization failures
- Use 500 for unknown failures

## API Response Format

Every successful endpoint must return:

```json
{
  "success": true,
  "message": "...",
  "data": {}
}
```

## Authentication Rules

- Use JWT bearer authentication
- Roles are `Admin`, `Manager`, and `Employee`
- Protect mutating endpoints with role-based authorization
- Only Admin can delete users, suppliers, products, and orders
- Employees can create orders but cannot delete data

## Database Rules

- Use SQL Server with EF Core code-first mappings
- Keep unique constraints on user email, user phone, supplier email, and product name
- Maintain foreign key relationships explicitly
- Use a stored procedure for supplier order reporting
- Preserve transactional integrity in order writes

## Git Commit Rules

- Commit in small logical units when working outside this environment
- Suggested commit grouping:
  - initial scaffold
  - models and DTOs
  - repositories
  - services
  - controllers
  - auth and Swagger
  - reporting scripts
  - documentation

## Never Violate

- Do not expose entities directly in controllers
- Do not put business logic in controllers
- Do not skip validation for incoming requests
- Do not weaken authorization rules without explicit instruction
- Do not remove the response envelope format
- Do not bypass the global exception middleware
- Do not change the order workflow without preserving stock validation and reversal behavior
