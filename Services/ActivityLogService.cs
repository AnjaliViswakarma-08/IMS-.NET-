using IMS.Data;
using IMS.DTOs.ActivityLogs;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Services;

public sealed class ActivityLogService : IActivityLogService
{
    private readonly AppDbContext _dbContext;

    public ActivityLogService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task LogAsync(int shopId, int userId, string action, string details, CancellationToken cancellationToken)
    {
        var log = new ActivityLog
        {
            ShopId = shopId,
            UserId = userId,
            Action = action,
            Details = details,
            Timestamp = DateTime.UtcNow
        };

        await _dbContext.ActivityLogs.AddAsync(log, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ActivityLogResponseDto>> GetLogsAsync(int shopId, int ownerId, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ShopId == shopId, cancellationToken)
            ?? throw new NotFoundException($"Shop {shopId} not found.");

        if (shop.OwnerId != ownerId)
        {
            throw new ForbiddenException("Only the shop owner can view activity logs.");
        }

        return await _dbContext.ActivityLogs
            .Include(log => log.User)
            .Where(log => log.ShopId == shopId)
            .OrderByDescending(log => log.Timestamp)
            .Select(log => new ActivityLogResponseDto
            {
                Id = log.Id,
                UserName = $"{log.User!.FirstName} {log.User.LastName}",
                Action = log.Action,
                Details = log.Details,
                Timestamp = log.Timestamp
            })
            .ToListAsync(cancellationToken);
    }
}
