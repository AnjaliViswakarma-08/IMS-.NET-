using IMS.Helpers;
using IMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IMS.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await dbContext.Database.MigrateAsync();

        if (!await dbContext.Users.AnyAsync())
        {
            var admin = new User
            {
                FirstName = "System",
                LastName = "Admin",
                Age = 30,
                Gender = "Other",
                Address = "Head Office",
                Phone = "+10000000001",
                Email = "admin@ims.local",
                Role = RoleNames.Admin,
                CreatedDate = DateTime.UtcNow
            };
            admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

            var manager = new User
            {
                FirstName = "Inventory",
                LastName = "Manager",
                Age = 32,
                Gender = "Other",
                Address = "Branch Office",
                Phone = "+10000000002",
                Email = "manager@ims.local",
                Role = RoleNames.Manager,
                CreatedDate = DateTime.UtcNow
            };
            manager.PasswordHash = passwordHasher.HashPassword(manager, "Manager@123");

            var employee = new User
            {
                FirstName = "Store",
                LastName = "Employee",
                Age = 25,
                Gender = "Other",
                Address = "Warehouse",
                Phone = "+10000000003",
                Email = "employee@ims.local",
                Role = RoleNames.Employee,
                CreatedDate = DateTime.UtcNow
            };
            employee.PasswordHash = passwordHasher.HashPassword(employee, "Employee@123");

            await dbContext.Users.AddRangeAsync(admin, manager, employee);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Suppliers.AnyAsync())
        {
            var suppliers = new[]
            {
                new Supplier { SupplierName = "Northwind Supplies", ContactPerson = "Alice Carter", Phone = "+12025550101", Email = "sales@northwind.com", Address = "New York" },
                new Supplier { SupplierName = "Contoso Wholesale", ContactPerson = "Bob Martin", Phone = "+12025550102", Email = "contact@contoso.com", Address = "Chicago" }
            };

            await dbContext.Suppliers.AddRangeAsync(suppliers);
            await dbContext.SaveChangesAsync();
        }

        if (!await dbContext.Products.AnyAsync())
        {
            var supplierId1 = await dbContext.Suppliers.Select(supplier => supplier.SupplierId).OrderBy(id => id).FirstAsync();
            var supplierId2 = await dbContext.Suppliers.Select(supplier => supplier.SupplierId).OrderByDescending(id => id).FirstAsync();

            var products = new[]
            {
                new Product { ProductName = "Laptop", Description = "Business laptop", Price = 850.00m, QuantityInStock = 20, SupplierId = supplierId1, CreatedDate = DateTime.UtcNow },
                new Product { ProductName = "Mouse", Description = "Wireless mouse", Price = 25.00m, QuantityInStock = 150, SupplierId = supplierId1, CreatedDate = DateTime.UtcNow },
                new Product { ProductName = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m, QuantityInStock = 80, SupplierId = supplierId2, CreatedDate = DateTime.UtcNow }
            };

            await dbContext.Products.AddRangeAsync(products);
            await dbContext.SaveChangesAsync();
        }
    }
}
