using IMS.Models;

namespace IMS.Interfaces;

public interface IShopRepository
{
    Task<List<Shop>> GetAllAsync(CancellationToken cancellationToken);
    Task<Shop?> GetByIdAsync(int shopId, CancellationToken cancellationToken);
    Task<Shop?> GetByOwnerIdAsync(int ownerId, CancellationToken cancellationToken);
    Task<Shop?> GetByShopCodeAsync(string shopCode, CancellationToken cancellationToken);
    Task AddAsync(Shop shop, CancellationToken cancellationToken);
    void Update(Shop shop);
    void Remove(Shop shop);
}
