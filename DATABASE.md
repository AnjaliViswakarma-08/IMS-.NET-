# Database Documentation

This document describes the database schema of the Multi-Tenant Inventory Management System. It uses a **database-per-tenant** architecture with SQL Server.

---

## Database Architecture Overview

The system uses two types of databases:
1. **Central Database (`IMSDb`)**: Stores platform-wide metadata, users, profiles, shop applications, staff memberships, and audit logs.
2. **Tenant Databases (`IMS_Shop_X`)**: Each approved shop has its own isolated database that stores inventory data (Suppliers, Products, Orders, and OrderItems).

```text
  [ Central IMSDb ]
    ├── Users (Platform accounts)
    ├── UserProfiles (Optional user profile data)
    ├── OtpVerifications (Registration email OTPs)
    ├── Shops (Shop applications, codes, and DB names)
    ├── ShopStaff (Staff memberships and approvals)
    └── ActivityLogs (Shop audit logs)

  [ Tenant Database: IMS_Shop_1 ]
    ├── Suppliers (Isolated suppliers)
    ├── Products (Isolated products)
    ├── Orders (Isolated orders)
    └── OrderItems (Isolated order items)

  [ Tenant Database: IMS_Shop_2 ]
    ├── Suppliers
    ├── Products
    ├── Orders
    └── OrderItems
```

---

## 1. Central Database Schema (`IMSDb`)

Mapped via `AppDbContext`. Created and updated using EF Core Migrations.

### Users Table
Stores central accounts.
- `UserId` (int, Primary Key, Identity)
- `FirstName` (nvarchar(100), Required)
- `LastName` (nvarchar(100), Required)
- `Email` (nvarchar(200), Required, Unique)
- `PasswordHash` (nvarchar(500), Required)
- `IsEmailVerified` (bit, Required)
- `IsAdmin` (bit, Required)
- `CreatedDate` (datetime2, Required)

### UserProfiles Table
Stores optional profile fields (1-to-1 with Users).
- `Id` (int, Primary Key, Identity)
- `UserId` (int, Foreign Key to Users.UserId, Unique)
- `Age` (int, Nullable)
- `Gender` (nvarchar(20), Nullable)
- `Address` (nvarchar(250), Nullable)
- `Phone` (nvarchar(20), Nullable)
- `UpdatedAt` (datetime2, Required)

### OtpVerifications Table
Stores verification codes sent via email.
- `Id` (int, Primary Key, Identity)
- `UserId` (int, Foreign Key to Users.UserId)
- `OtpCode` (nvarchar(6), Required)
- `ExpiresAt` (datetime2, Required)
- `IsUsed` (bit, Required)
- `CreatedAt` (datetime2, Required)

### Shops Table
Stores shop application details (1 shop maximum per user).
- `ShopId` (int, Primary Key, Identity)
- `ShopName` (nvarchar(200), Required)
- `Address` (nvarchar(500), Required)
- `GstIn` (nvarchar(15), Required, Unique)
- `Email` (nvarchar(200), Nullable)
- `Website` (nvarchar(300), Nullable)
- `Phone` (nvarchar(20), Nullable)
- `Description` (nvarchar(1000), Nullable)
- `Category` (nvarchar(100), Nullable)
- `OwnerId` (int, Foreign Key to Users.UserId, Unique)
- `Status` (nvarchar(20), Required) — "Pending", "Approved", "Rejected"
- `DatabaseName` (nvarchar(100), Nullable) — "IMS_Shop_X"
- `ShopCode` (nvarchar(20), Nullable, Unique) — "SHOP-XXXXXX"
- `CreatedDate` (datetime2, Required)
- `ApprovedDate` (datetime2, Nullable)

### ShopStaff Table
Tracks staff requests, invites, and leave history.
- `Id` (int, Primary Key, Identity)
- `ShopId` (int, Foreign Key to Shops.ShopId)
- `UserId` (int, Foreign Key to Users.UserId)
- `Status` (nvarchar(20), Required) — "Pending", "Active", "Left"
- `RequestedDate` (datetime2, Required)
- `ApprovedDate` (datetime2, Nullable)
- `LeftDate` (datetime2, Nullable)

### ActivityLogs Table
Stores audit logs for shop owners.
- `Id` (int, Primary Key, Identity)
- `ShopId` (int, Foreign Key to Shops.ShopId)
- `UserId` (int, Foreign Key to Users.UserId)
- `Action` (nvarchar(100), Required) — e.g. "Create Product"
- `Details` (nvarchar(1000), Required)
- `Timestamp` (datetime2, Required)

---

## 2. Tenant Database Schema (`IMS_Shop_X`)

Mapped via `TenantDbContext`. Provisioned dynamically on shop approval using EF Core `Database.EnsureCreated()`.

### Suppliers Table
- `SupplierId` (int, Primary Key, Identity)
- `SupplierName` (nvarchar(150), Required)
- `ContactPerson` (nvarchar(150), Required)
- `Phone` (nvarchar(20), Required)
- `Email` (nvarchar(200), Required, Unique)
- `Address` (nvarchar(250), Required)

### Products Table
- `ProductId` (int, Primary Key, Identity)
- `ProductName` (nvarchar(150), Required, Unique)
- `Description` (nvarchar(500), Required)
- `Price` (decimal(18,2), Required)
- `QuantityInStock` (int, Required)
- `SupplierId` (int, Foreign Key to Suppliers.SupplierId)
- `CreatedDate` (datetime2, Required)

### Orders Table
- `OrderId` (int, Primary Key, Identity)
- `OrderDate` (datetime2, Required)
- `UserId` (int, Required) — FK referencing Users in the Central DB (Not physically joined)
- `TotalAmount` (decimal(18,2), Required)

### OrderItems Table
- `OrderItemId` (int, Primary Key, Identity)
- `OrderId` (int, Foreign Key to Orders.OrderId)
- `ProductId` (int, Foreign Key to Products.ProductId)
- `Quantity` (int, Required)
- `UnitPrice` (decimal(18,2), Required)
- `TotalPrice` (decimal(18,2), Required)

---

## Stored Procedure Reporting (In Tenant Databases)

Each tenant database contains a reporting stored procedure to aggregate supplier orders.

**SQL Script**: [StoredProcedures/sp_GetSupplierOrderReport.sql](file:///f:/Projects/IMS-.NET-/StoredProcedures/sp_GetSupplierOrderReport.sql)
```sql
CREATE OR ALTER PROCEDURE dbo.sp_GetSupplierOrderReport
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SupplierName,
        COALESCE(SUM(oi.Quantity), 0) AS TotalQuantityOrdered,
        COALESCE(SUM(oi.TotalPrice), 0) AS TotalOrderValue
    FROM Suppliers AS s
    LEFT JOIN Products AS p ON p.SupplierId = s.SupplierId
    LEFT JOIN OrderItems AS oi ON oi.ProductId = p.ProductId
    GROUP BY s.SupplierName
    ORDER BY s.SupplierName;
END;
```

---

## Database Seeding (Central DB)

When the application starts, it runs `DbInitializer.InitializeAsync` to migrate the central database and seed the platform administrator.

### Seeded Admin Credentials
- **Email**: `godamm.warehouse@gmail.com`
- **Password**: `Admin@Godam1097`
- **Role/Privilege**: `IsAdmin = true` (pre-verified, bypasses OTP requirement)
