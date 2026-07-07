using IMS.DTOs.ActivityLogs;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers;

[ApiController]
[Route("api/shops/{shopId:int}/logs")]
[Authorize]
public sealed class ActivityLogsController : ControllerBase
{
    private readonly IActivityLogService _activityLogService;

    public ActivityLogsController(IActivityLogService activityLogService)
    {
        _activityLogService = activityLogService;
    }

    /// <summary>Gets the activity logs of the specified shop. (Owner only)</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ActivityLogResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ActivityLogResponseDto>>>> GetLogs(int shopId, CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();
        var logs = await _activityLogService.GetLogsAsync(shopId, ownerId, cancellationToken);
        return Ok(ApiResponse<List<ActivityLogResponseDto>>.Ok(logs));
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(claim) || !int.TryParse(claim, out var userId))
        {
            throw new UnauthorizedAccessException("User identification is missing or invalid.");
        }
        return userId;
    }
}
