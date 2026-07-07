using IMS.Models;

namespace IMS.Interfaces;

public interface ITenantService
{
    Task CreateShopDatabaseAsync(Shop shop, CancellationToken cancellationToken);

    Task<Data.TenantDbContext> GetTenantContextAsync(int shopId, CancellationToken cancellationToken);
}
