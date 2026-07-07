# Architecture Overview

This document describes the multi-tenant architecture of the Inventory Management System (IMS). It is designed to be easily understood by developers familiar with Spring Boot.

---

## Layered Architecture (Multi-Tenant)

The backend divides data and requests into two distinct scopes:
1. **Central Scope**: Handles users, authentication, email OTP verification, shop applications, staff approvals, and activity logs.
2. **Tenant Scope**: Handles isolated product inventory, suppliers, orders, and reporting for each individual shop.

```text
       HTTP Request
            | (X-Shop-Id Header)
            v
   TenantMiddleware (Tenant validation & context builder)
            |
            +--------------> Central AppDbContext (Central DB: Users, Shops, Logs)
            |
            v
      Controller (Thin endpoint)
            |
            v
       Service Layer (Orchestrates logic + Activity Logs)
            |
            v
     Repository Layer (Scoped data operations)
            |
            v
     TenantDbContext (Dynamic DB connection -> IMS_Shop_X database)
```

---

## Central vs Tenant Database Flow

### 1. Central Database Flow (Platform Metadata)
- Uses `AppDbContext` connected to the central SQL Server database `IMSDb`.
- Manages global operations: `/api/auth/*` (register, login, verify-otp), `/api/profile/*` (profile details), `/api/shops/*` (shop applications), `/api/staff/*` (staff invite & leave), and `/api/admin/*` (shop approval).

### 2. Tenant Database Flow (Shop Inventory)
- Uses `TenantDbContext` targeting a separate database (`IMS_Shop_X`) for each shop.
- Initiated when a request hits `/api/inventory/**` with a `X-Shop-Id` header.
- `TenantMiddleware` verifies that the active user belongs to the shop (as Owner or active Staff).
- The middleware resolved database connection name (e.g. `IMS_Shop_7`) and initializes `TenantDbContext` dynamically.

---

## Spring Boot to ASP.NET Core Translation Guide

If you have a Spring Boot background, here is how the architectural concepts match up:

| Spring Boot Concept | ASP.NET Core Equivalent | Relatable Analogy / Details |
|---|---|---|
| `@RestController` | `[ApiController] ControllerBase` | Maps routes to actions. Keeps controller classes thin. |
| `HandlerInterceptor` / `Filter` | `Middleware` | Request-response interceptors. `TenantMiddleware` behaves like a tenant filter. |
| `Spring Security` | `AddAuthentication().AddJwtBearer()` | JWT bearer authentication middleware to load security claims. |
| `JpaRepository<T, ID>` | `Repository Pattern` | Repositories hide the details of database access. |
| `Hibernate` / `Spring Data JPA` | `Entity Framework Core (EF Core)` | Code-first Object-Relational Mapper (ORM). |
| `Hibernate Validator` | `FluentValidation` | Explicit validator classes (e.g., `ShopApplyDtoValidator`) to validate inputs. |
| `MapStruct` | `AutoMapper` | Automates mapping between database entities and DTOs. |
| `@Configuration` | `Program.cs` | Central file where dependencies are registered in the DI container. |

---

## Major Business Flows

### 1. User Registration & Email OTP Flow
1. User registers via `/api/auth/register`.
2. User is saved in the central DB as unverified (`IsEmailVerified = false`).
3. A 6-digit random code is generated, saved in `OtpVerifications`, and sent via MailKit to the user's email.
4. User submits the code via `/api/auth/verify-otp`.
5. User is marked verified and can now log in or apply for a shop.

### 2. Shop Approval Flow
1. Verified user applies for a shop via `/api/shops/apply` (Max 1 shop per user).
2. Platform Admin checks pending applications via `/api/admin/shops/pending`.
3. Admin approves application via `/api/admin/shops/{id}/approve`.
4. System automatically:
   - Generates a unique `ShopCode` (e.g. `SHOP-K3N8Y2`).
   - Dynamically provisions a new SQL Server database (e.g. `IMS_Shop_3`).
   - Runs database schema creation (`EnsureCreatedAsync()`).

### 3. Inventory Operation Flow (Multi-Tenant CRUD)
1. Owner or Staff calls an inventory endpoint (e.g. `POST /api/inventory/products`) passing the header `X-Shop-Id: 3`.
2. `TenantMiddleware` validates their membership (checks if they are Owner or active Staff in central DB).
3. Middleware builds a dynamic `TenantDbContext` connected to `IMS_Shop_3`.
4. Downstream service performs the product operation on the isolated database.
5. Service writes to the central activity log: *"[User Name] created product [Product Name]"*.
