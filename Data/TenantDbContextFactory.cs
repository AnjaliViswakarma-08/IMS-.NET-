using Microsoft.EntityFrameworkCore;

namespace IMS.Data;

public sealed class TenantDbContextFactory
{
    private readonly string _baseConnectionString;

    public TenantDbContextFactory(string baseConnectionString)
    {
        _baseConnectionString = baseConnectionString;
    }

    public TenantDbContext CreateContext(string databaseName)
    {
        var connectionString = _baseConnectionString.Replace("Database=IMSDb", $"Database={databaseName}");
        var options = new DbContextOptionsBuilder<TenantDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TenantDbContext(options);
    }
}
