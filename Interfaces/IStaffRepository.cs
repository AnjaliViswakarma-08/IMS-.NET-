using IMS.Models;

namespace IMS.Interfaces;

public interface IStaffRepository
{
    Task<List<ShopStaff>> GetByShopIdAsync(int shopId, CancellationToken cancellationToken);
    Task<ShopStaff?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<ShopStaff?> GetActiveStaffAsync(int shopId, int userId, CancellationToken cancellationToken);
    Task AddAsync(ShopStaff staff, CancellationToken cancellationToken);
    void Update(ShopStaff staff);
    void Remove(ShopStaff staff);
}
