using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class ShopRepository : IShopRepository
{
    private readonly AppDbContext _dbContext;

    public ShopRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Shop>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.Shops.Include(s => s.Owner).OrderBy(s => s.ShopId).ToListAsync(cancellationToken);

    public Task<Shop?> GetByIdAsync(int shopId, CancellationToken cancellationToken) =>
        _dbContext.Shops.Include(s => s.Owner).FirstOrDefaultAsync(s => s.ShopId == shopId, cancellationToken);

    public Task<Shop?> GetByOwnerIdAsync(int ownerId, CancellationToken cancellationToken) =>
        _dbContext.Shops.Include(s => s.Owner).FirstOrDefaultAsync(s => s.OwnerId == ownerId, cancellationToken);

    public Task<Shop?> GetByShopCodeAsync(string shopCode, CancellationToken cancellationToken) =>
        _dbContext.Shops.Include(s => s.Owner).FirstOrDefaultAsync(s => s.ShopCode == shopCode, cancellationToken);

    public Task AddAsync(Shop shop, CancellationToken cancellationToken) =>
        _dbContext.Shops.AddAsync(shop, cancellationToken).AsTask();

    public void Update(Shop shop) => _dbContext.Shops.Update(shop);

    public void Remove(Shop shop) => _dbContext.Shops.Remove(shop);
}
