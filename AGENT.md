# AGENT.md

This file is the operating guide for future AI coding agents working on this Multi-Tenant Inventory Management System backend.

## Project Architecture Summary (For Spring Boot Minds)

If you are coming from Spring Boot, here is how the architecture translates:
- **Central DB (IMSDb)**: Holds global information (Users, Profiles, OTPs, Shops, Staff memberships, Activity Logs). It is like a global database in a multi-tenant Spring application.
- **Tenant DB (IMS_Shop_X)**: Each approved shop has its own isolated database containing `Suppliers`, `Products`, `Orders`, and `OrderItems`. This is equivalent to a **database-per-tenant** architecture.
- **TenantMiddleware**: Extracts the `X-Shop-Id` header, checks if the user has access (as Owner or active Staff), and injects a scoped `TenantDbContext` targeting that shop's database. It functions like a dynamic DataSourceRouter or TenantInterceptor in Spring.
- **ShopContext**: A scoped state class that holds the current `ShopId`, `UserId`, and `IsOwner` status. It is injected into services to easily identify the active tenant and user.

## Folder Responsibilities

- `Controllers`: HTTP endpoints. Handles path routing, model validation, and wrapping responses in `ApiResponse<T>`.
- `Services`: Orchestrates business logic, manages database transactions, and coordinates database updates.
- `Repositories`: Performs query execution and data mutations against either the central DB (`AppDbContext`) or tenant DB (`TenantDbContext`).
- `Interfaces`: Contains dependency injection contracts.
- `Models`: Database entities (Central entities are mapped in `AppDbContext`; Tenant entities are mapped in `TenantDbContext`).
- `DTOs`: Request and Response contracts. Prevents database model leak.
- `Data`: Holds DB Contexts, factories, and seed initializers.
- `Configurations`: Entity configurations using Fluent API. Central configurations apply to `AppDbContext`, and Tenant configurations apply to `TenantDbContext`.
- `Middleware`: Contains global exception handling and tenant context routing.
- `Mappings`: AutoMapper profiles (similar to MapStruct in Spring).
- `Validators`: FluentValidation rules (similar to Jakarta Validation/Hibernate Validator in Spring).
- `Helpers`: Shared response models, custom exceptions, authorization attributes, and options classes.

## Critical Operating Rules

### 1. Database Boundaries
- **AppDbContext** is only for central database tables (Users, Profiles, OTPs, Shops, ShopStaff, ActivityLogs).
- **TenantDbContext** is only for tenant database tables (Suppliers, Products, Orders, OrderItems).
- Never mix tables between the context configurations.
- Services working with inventory MUST accept `TenantDbContext` via constructor injection (which is dynamically resolved per-request).

### 2. Multi-Tenant Authorization
- All endpoints under `/api/inventory/**` are intercepted by `TenantMiddleware` and require the `X-Shop-Id` header.
- The middleware automatically blocks access (returns 403) if the authenticated user is not the Owner or an active Staff member of that shop.
- Do not add manual role-checks like `[Authorize(Roles = "...")]` to inventory controllers unless it restricts access further. Membership verification is handled globally by the middleware.

### 3. Contextual Roles & Actions
- **Admin**: Seeded platform-level administrator. Can list all shops, view all users, and approve/reject shop applications. Admin cannot access any shop's private inventory database.
- **Owner**: The user who applied for and owns the shop. Can perform full inventory CRUD, invite/approve staff, and view activity logs.
- **Staff**: Users approved by the Owner to work in the shop. Can perform full inventory CRUD, but cannot manage staff or view activity logs.

### 4. Activity Logging
- All write/mutation operations in inventory services (Create, Update, Delete for suppliers, products, and orders) must invoke `IActivityLogService.LogAsync(...)` after database changes are committed.
- Example:
  ```csharp
  await _activityLogService.LogAsync(_shopContext.ShopId, _shopContext.UserId, "Action Name", "Action Details", cancellationToken);
  ```

### 5. Transactional Integrity
- Inventory service mutations must run inside a transaction on `TenantDbContext`.
- Always restore inventory stock (add back quantities) before updating or deleting orders.
