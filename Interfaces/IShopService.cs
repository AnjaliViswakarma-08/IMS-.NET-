using IMS.DTOs.Shops;

namespace IMS.Interfaces;

public interface IShopService
{
    Task<ShopResponseDto> ApplyAsync(int userId, ShopApplyDto dto, CancellationToken cancellationToken);

    Task<ShopResponseDto> ApproveAsync(int shopId, CancellationToken cancellationToken);

    Task<ShopResponseDto> RejectAsync(int shopId, CancellationToken cancellationToken);

    Task<List<ShopResponseDto>> GetAllPendingAsync(CancellationToken cancellationToken);

    Task<List<ShopResponseDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<ShopResponseDto> GetMyShopAsync(int userId, CancellationToken cancellationToken);

    Task<ShopResponseDto> GetByIdAsync(int shopId, CancellationToken cancellationToken);

    Task<ShopResponseDto?> SearchByShopCodeAsync(string shopCode, CancellationToken cancellationToken);
}
