using IMS.DTOs.Staff;

namespace IMS.Interfaces;

public interface IStaffService
{
    Task<StaffResponseDto> RequestJoinAsync(int userId, StaffJoinRequestDto dto, CancellationToken cancellationToken);

    Task<StaffResponseDto> InviteAsync(int shopId, int ownerId, StaffInviteDto dto, CancellationToken cancellationToken);

    Task<StaffResponseDto> ApproveAsync(int requestId, int ownerId, CancellationToken cancellationToken);

    Task<StaffResponseDto> RejectAsync(int requestId, int ownerId, CancellationToken cancellationToken);

    Task LeaveAsync(int shopId, int userId, CancellationToken cancellationToken);

    Task<List<StaffResponseDto>> GetShopStaffAsync(int shopId, CancellationToken cancellationToken);

    Task<List<StaffResponseDto>> GetPendingRequestsAsync(int shopId, int ownerId, CancellationToken cancellationToken);
}
