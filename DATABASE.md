# Database Documentation

## ER Diagram

```text
Supplier (1) ----< Product (many)
User (1) ------< Order (many)
Order (1) ----< OrderItem (many)
Product (1) ---< OrderItem (many)
```

## Tables

### Users

- `UserId` int, primary key, identity
- `FirstName` nvarchar(100), required
- `LastName` nvarchar(100), required
- `Age` int, required
- `Gender` nvarchar(20), required
- `Address` nvarchar(250), required
- `Phone` nvarchar(20), required, unique
- `Email` nvarchar(200), required, unique
- `Role` nvarchar(50), required
- `PasswordHash` nvarchar(500), required
- `CreatedDate` datetime2, required

### Suppliers

- `SupplierId` int, primary key, identity
- `SupplierName` nvarchar(150), required
- `ContactPerson` nvarchar(150), required
- `Phone` nvarchar(20), required
- `Email` nvarchar(200), required, unique
- `Address` nvarchar(250), required

### Products

- `ProductId` int, primary key, identity
- `ProductName` nvarchar(150), required, unique
- `Description` nvarchar(500), required
- `Price` decimal(18,2), required
- `QuantityInStock` int, required
- `SupplierId` int, foreign key to Suppliers
- `CreatedDate` datetime2, required

### Orders

- `OrderId` int, primary key, identity
- `OrderDate` datetime2, required
- `UserId` int, foreign key to Users
- `TotalAmount` decimal(18,2), required

### OrderItems

- `OrderItemId` int, primary key, identity
- `OrderId` int, foreign key to Orders
- `ProductId` int, foreign key to Products
- `Quantity` int, required
- `UnitPrice` decimal(18,2), required
- `TotalPrice` decimal(18,2), required

## Relationships

- One supplier can have many products
- One user can have many orders
- One order can have many order items
- One product can appear in many order items

## Foreign Keys

- `Products.SupplierId -> Suppliers.SupplierId`
- `Orders.UserId -> Users.UserId`
- `OrderItems.OrderId -> Orders.OrderId`
- `OrderItems.ProductId -> Products.ProductId`

## Indexes

- Unique index on `Users.Email`
- Unique index on `Users.Phone`
- Unique index on `Suppliers.Email`
- Unique index on `Products.ProductName`

## Constraints

- User age must be greater than 18
- Product price must be greater than 0
- Product quantity must be greater than or equal to 0
- Order item quantity must be greater than 0
- Order totals and line totals use decimal precision `18,2`

## Migration Steps

1. Update the entity model or configuration.
2. Run a migration command.
3. Apply the migration to the database.
4. Verify the generated schema in SQL Server.

Example commands:

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## SQL Server Setup

- Use LocalDB for local development or a SQL Server instance for deployment
- Ensure `TrustServerCertificate=True` is enabled for local testing if needed
- Confirm the connection string in `appsettings.json`

## Database Creation

The application uses EF Core code-first and creates the database during startup after migrations are applied.

Seeded development database name:

- `IMSDb`

## Seed Data

Seeded data includes:

- Admin user
- Manager user
- Employee user
- Sample suppliers
- Sample products

Default login credentials:

- `admin@ims.local` / `Admin@123`
- `manager@ims.local` / `Manager@123`
- `employee@ims.local` / `Employee@123`

## Stored Procedure Creation

The reporting script is stored in:

- `StoredProcedures/sp_GetSupplierOrderReport.sql`

It creates the procedure:

- `dbo.sp_GetSupplierOrderReport`

### Procedure Logic

The procedure returns:

- Supplier Name
- Total Quantity Ordered
- Total Order Value

It aggregates data from suppliers, products, and order items.

## Stored Procedure Execution

Example:

```sql
EXEC dbo.sp_GetSupplierOrderReport;
```

The API endpoint calls the same procedure through the reporting repository.

## Sample SQL Queries

```sql
SELECT * FROM Users;
SELECT * FROM Suppliers;
SELECT * FROM Products;
SELECT * FROM Orders;
SELECT * FROM OrderItems;
```

## Testing Checklist

- Confirm the database exists
- Confirm tables are created
- Confirm relationships are enforced
- Confirm unique constraints work
- Confirm seeded data exists
- Confirm login works with seeded users
- Confirm order creation reduces stock
- Confirm order delete restores stock
- Confirm report procedure returns expected totals

## Swagger Testing Workflow

1. Open Swagger UI.
2. Call `/api/auth/login`.
3. Copy the JWT token.
4. Click Authorize in Swagger.
5. Test CRUD endpoints.
6. Test the report endpoint.
7. Validate authorization by trying protected actions with different roles.

## Troubleshooting

- If login fails, check the seeded credentials and JWT settings.
- If EF migrations fail, verify the SQL Server connection string.
- If Swagger does not show comments, confirm XML documentation output is enabled.
- If report results are empty, verify that orders and products exist in the database.
- If stock does not change, confirm the order endpoints are calling the service layer and not bypassing it.
