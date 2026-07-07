# Multi-Tenant Inventory Management System (IMS) API

IMS is a backend-only ASP.NET Core 10 Web API designed as a SaaS platform for inventory management. It uses a **database-per-tenant** approach to isolate data for each shop, and includes MailKit-powered email OTP verification, contextual Role-Based Access Control (RBAC), and activity logging.

---

## Key Features

- **Email OTP Verification**: Registration sends a 6-digit OTP code using Gmail SMTP (MailKit) to verify user emails.
- **Tenant Isolation**: Each approved shop has its own isolated database (e.g. `IMS_Shop_X`), separating inventory data completely.
- **Shop Applications**: Verified users can submit a shop application (with GST IN, Category, and optional contact info). Maximum 1 shop per user.
- **Platform Admin Panel**: Seeded platform admin can approve/reject shop applications. Approval automatically provisions the shop's database.
- **Staff Join & Leave**: Users can search for approved shops by their unique code, apply to join, and leave active staff memberships to switch shops.
- **Activity Logging**: Captures an audit trail of all inventory write operations (Owner can view, Staff cannot).
- **Global Error Handling**: Middleware catches all domain and validation exceptions, returning a consistent JSON envelope.

---

## Tech Stack

- **ASP.NET Core 10**
- **Entity Framework Core (EF Core)**
- **SQL Server / LocalDB**
- **MailKit** (SMTP email delivery)
- **dotenv.net** (Environment configuration files)
- **AutoMapper**
- **FluentValidation**
- **Swagger UI** (interactive API testing surface)

---

## Project Structure

```text
IMS/
├── Controllers/         # Endpoint routing and validation wrappers
├── Services/            # Business logic and operations orchestration
├── Repositories/        # Scoped data access queries
├── Interfaces/          # Dependency injection contract interfaces
├── Models/              # Central and Tenant DB entities
├── DTOs/                # Scoped request and response models
├── Data/                # DbContexts, Factories, and Seed Initializers
├── Configurations/      # Fluent API mappings
├── Helpers/             # Custom attributes, exceptions, options classes
├── Middleware/          # Global Exception Handling & Tenant interception
├── Validators/          # Input schema validations
└── Program.cs           # Configuration and dependency injection entry point
```

---

## Quick Setup & Run

### 1. Configure Secrets (`.env` file)
Create a `.env` file in the project root directory:
```env
DB_CONNECTION_STRING=Server=(localdb)\\MSSQLLocalDB;Database=IMSDb;Trusted_Connection=True;TrustServerCertificate=True
JWT_ISSUER=IMS
JWT_AUDIENCE=IMS
JWT_KEY=IMS_SUPER_SECRET_KEY_CHANGE_ME_1234567890
JWT_EXPIRY_MINUTES=60
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USERNAME=your-email@gmail.com
SMTP_PASSWORD=your-gmail-app-password
OTP_EXPIRY_MINUTES=10
```

### 2. Apply Migrations to Central Database
Run these commands in your terminal:
```powershell
# Create fresh initial migration for AppDbContext (Platform database)
dotnet ef migrations add InitialCreate --context AppDbContext

# Apply migration to setup IMSDb and seed Godam Admin
dotnet ef database update --context AppDbContext
```

### 3. Run the Project
```powershell
dotnet run
```

### 4. Interactive Test Surface (Swagger)
Open: `https://localhost:<port>/swagger`

---

## API Endpoints List

### 1. Platform Authentication (Public)
- `POST /api/auth/register` — Registers new account.
- `POST /api/auth/verify-otp` — Verifies OTP to unlock account.
- `POST /api/auth/resend-otp` — Resends a fresh OTP.
- `POST /api/auth/login` — Logs in and returns a JWT token.

### 2. User Profiles
- `GET /api/profile` — Gets current user profile and active shop context.
- `PUT /api/profile` — Updates optional profile fields (age, gender, address, phone).

### 3. Shop Management
- `POST /api/shops/apply` — Apply for a shop (requires GST IN).
- `GET /api/shops/my` — Get owned shop details.
- `GET /api/shops/search?code=SHOP-XXXXXX` — Search shop by shop code.
- `GET /api/shops/{id}` — Get shop details by ID.

### 4. Staff Management
- `POST /api/staff/join` — Request to join a shop using its shop code.
- `POST /api/shops/{shopId}/staff/invite` — Invite staff by email (Owner only).
- `POST /api/shops/{shopId}/staff/{id}/approve` — Approve pending request (Owner only).
- `POST /api/shops/{shopId}/staff/{id}/reject` — Reject pending request (Owner only).
- `POST /api/shops/{shopId}/staff/leave` — Leave current shop's active staff list.
- `GET /api/shops/{shopId}/staff` — List active staff.
- `GET /api/shops/{shopId}/staff/pending` — List pending staff requests (Owner only).

### 5. Isolated Inventory (Requires `X-Shop-Id` Header)
- `/api/inventory/suppliers` [GET, POST, PUT, DELETE] — Shop-isolated Supplier CRUD.
- `/api/inventory/products` [GET, POST, PUT, DELETE] — Shop-isolated Product CRUD.
- `/api/inventory/orders` [GET, POST, PUT, DELETE] — Shop-isolated Order CRUD (with transaction-based stock updates).
- `/api/inventory/reports/supplier-orders` [GET] — Stored procedure supplier summary report.

### 6. Activity Logs (Audit Trail)
- `GET /api/shops/{shopId}/logs` — View audit logs of inventory actions (Owner only).

### 7. Platform Admin
- `GET /api/admin/users` — List platform users.
- `GET /api/admin/shops` — List all shops.
- `GET /api/admin/shops/pending` — List pending shop applications.
- `POST /api/admin/shops/{id}/approve` — Approves application and provisions isolated database.
- `POST /api/admin/shops/{id}/reject` — Rejects application.
