using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class StaffRepository : IStaffRepository
{
    private readonly AppDbContext _dbContext;

    public StaffRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ShopStaff>> GetByShopIdAsync(int shopId, CancellationToken cancellationToken) =>
        _dbContext.ShopStaff.Include(ss => ss.User).Include(ss => ss.Shop).Where(ss => ss.ShopId == shopId).ToListAsync(cancellationToken);

    public Task<ShopStaff?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _dbContext.ShopStaff.Include(ss => ss.User).Include(ss => ss.Shop).FirstOrDefaultAsync(ss => ss.Id == id, cancellationToken);

    public Task<ShopStaff?> GetActiveStaffAsync(int shopId, int userId, CancellationToken cancellationToken) =>
        _dbContext.ShopStaff.FirstOrDefaultAsync(ss => ss.ShopId == shopId && ss.UserId == userId && ss.Status == "Active", cancellationToken);

    public Task AddAsync(ShopStaff staff, CancellationToken cancellationToken) =>
        _dbContext.ShopStaff.AddAsync(staff, cancellationToken).AsTask();

    public void Update(ShopStaff staff) => _dbContext.ShopStaff.Update(staff);

    public void Remove(ShopStaff staff) => _dbContext.ShopStaff.Remove(staff);
}
