using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly TenantDbContext _dbContext;

    public ProductRepository(TenantDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Product>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.Products
            .AsNoTracking()
            .Include(product => product.Supplier)
            .OrderBy(product => product.ProductId)
            .ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken) =>
        _dbContext.Products.FirstOrDefaultAsync(product => product.ProductId == productId, cancellationToken);

    public Task<Product?> GetByIdWithSupplierAsync(int productId, CancellationToken cancellationToken) =>
        _dbContext.Products.Include(product => product.Supplier)
            .FirstOrDefaultAsync(product => product.ProductId == productId, cancellationToken);

    public Task<bool> ExistsByNameAsync(string productName, int? excludeProductId, CancellationToken cancellationToken) =>
        _dbContext.Products.AnyAsync(product =>
            product.ProductName.ToLower() == productName.ToLower() && (!excludeProductId.HasValue || product.ProductId != excludeProductId.Value),
            cancellationToken);

    public Task AddAsync(Product product, CancellationToken cancellationToken) => _dbContext.Products.AddAsync(product, cancellationToken).AsTask();

    public void Update(Product product) => _dbContext.Products.Update(product);

    public void Remove(Product product) => _dbContext.Products.Remove(product);
}
