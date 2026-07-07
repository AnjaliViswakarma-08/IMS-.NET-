using IMS.DTOs.ActivityLogs;

namespace IMS.Interfaces;

public interface IActivityLogService
{
    Task LogAsync(int shopId, int userId, string action, string details, CancellationToken cancellationToken);

    Task<List<ActivityLogResponseDto>> GetLogsAsync(int shopId, int ownerId, CancellationToken cancellationToken);
}
