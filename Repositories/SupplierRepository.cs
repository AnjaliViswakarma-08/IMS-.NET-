using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class SupplierRepository : ISupplierRepository
{
    private readonly TenantDbContext _dbContext;

    public SupplierRepository(TenantDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Supplier>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.Suppliers.AsNoTracking().OrderBy(supplier => supplier.SupplierId).ToListAsync(cancellationToken);

    public Task<Supplier?> GetByIdAsync(int supplierId, CancellationToken cancellationToken) =>
        _dbContext.Suppliers.FirstOrDefaultAsync(supplier => supplier.SupplierId == supplierId, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludeSupplierId, CancellationToken cancellationToken) =>
        _dbContext.Suppliers.AnyAsync(supplier =>
            supplier.Email.ToLower() == email.ToLower() && (!excludeSupplierId.HasValue || supplier.SupplierId != excludeSupplierId.Value),
            cancellationToken);

    public Task AddAsync(Supplier supplier, CancellationToken cancellationToken) => _dbContext.Suppliers.AddAsync(supplier, cancellationToken).AsTask();

    public void Update(Supplier supplier) => _dbContext.Suppliers.Update(supplier);

    public void Remove(Supplier supplier) => _dbContext.Suppliers.Remove(supplier);
}
