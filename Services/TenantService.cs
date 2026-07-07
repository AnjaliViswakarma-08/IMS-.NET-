using IMS.Data;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Services;

public sealed class TenantService : ITenantService
{
    private readonly AppDbContext _centralDb;
    private readonly TenantDbContextFactory _factory;

    public TenantService(AppDbContext centralDb, TenantDbContextFactory factory)
    {
        _centralDb = centralDb;
        _factory = factory;
    }

    public async Task CreateShopDatabaseAsync(Shop shop, CancellationToken cancellationToken)
    {
        var databaseName = $"IMS_Shop_{shop.ShopId}";
        shop.DatabaseName = databaseName;

        await using var tenantContext = _factory.CreateContext(databaseName);
        await tenantContext.Database.EnsureCreatedAsync(cancellationToken);
    }

    public async Task<TenantDbContext> GetTenantContextAsync(int shopId, CancellationToken cancellationToken)
    {
        var shop = await _centralDb.Shops
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ShopId == shopId && s.Status == "Approved", cancellationToken)
            ?? throw new NotFoundException($"Approved shop {shopId} was not found.");

        if (string.IsNullOrEmpty(shop.DatabaseName))
        {
            throw new NotFoundException($"Shop {shopId} does not have an assigned database.");
        }

        return _factory.CreateContext(shop.DatabaseName);
    }
}
