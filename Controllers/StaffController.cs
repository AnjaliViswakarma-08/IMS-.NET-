using IMS.DTOs.Staff;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers;

[ApiController]
[Authorize]
public sealed class StaffController : ControllerBase
{
    private readonly IStaffService _staffService;

    public StaffController(IStaffService staffService)
    {
        _staffService = staffService;
    }

    /// <summary>Submits a request to join a shop using its unique Shop Code.</summary>
    [HttpPost("api/staff/join")]
    [ProducesResponseType(typeof(ApiResponse<StaffResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StaffResponseDto>>> RequestJoin([FromBody] StaffJoinRequestDto dto, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var response = await _staffService.RequestJoinAsync(userId, dto, cancellationToken);
        return Ok(ApiResponse<StaffResponseDto>.Ok(response, "Join request submitted."));
    }

    /// <summary>Invites a user to join the shop as staff using their email address. (Owner only)</summary>
    [HttpPost("api/shops/{shopId:int}/staff/invite")]
    [ProducesResponseType(typeof(ApiResponse<StaffResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StaffResponseDto>>> Invite(int shopId, [FromBody] StaffInviteDto dto, CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();
        var response = await _staffService.InviteAsync(shopId, ownerId, dto, cancellationToken);
        return Ok(ApiResponse<StaffResponseDto>.Ok(response, "Staff invitation sent."));
    }

    /// <summary>Approves a staff join/invite request. (Owner only)</summary>
    [HttpPost("api/shops/{shopId:int}/staff/{requestId:int}/approve")]
    [ProducesResponseType(typeof(ApiResponse<StaffResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StaffResponseDto>>> Approve(int shopId, int requestId, CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();
        var response = await _staffService.ApproveAsync(requestId, ownerId, cancellationToken);
        return Ok(ApiResponse<StaffResponseDto>.Ok(response, "Staff request approved. User is now active."));
    }

    /// <summary>Rejects or cancels a staff join/invite request. (Owner only)</summary>
    [HttpPost("api/shops/{shopId:int}/staff/{requestId:int}/reject")]
    [ProducesResponseType(typeof(ApiResponse<StaffResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<StaffResponseDto>>> Reject(int shopId, int requestId, CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();
        var response = await _staffService.RejectAsync(requestId, ownerId, cancellationToken);
        return Ok(ApiResponse<StaffResponseDto>.Ok(response, "Staff request rejected."));
    }

    /// <summary>Removes the current user from the shop's active staff list.</summary>
    [HttpPost("api/shops/{shopId:int}/staff/leave")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<string>>> Leave(int shopId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _staffService.LeaveAsync(shopId, userId, cancellationToken);
        return Ok(ApiResponse<string>.Ok(null, "You have left the shop."));
    }

    /// <summary>Lists all active staff members of the shop.</summary>
    [HttpGet("api/shops/{shopId:int}/staff")]
    [ProducesResponseType(typeof(ApiResponse<List<StaffResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<StaffResponseDto>>>> GetActiveStaff(int shopId, CancellationToken cancellationToken)
    {
        var staff = await _staffService.GetShopStaffAsync(shopId, cancellationToken);
        return Ok(ApiResponse<List<StaffResponseDto>>.Ok(staff));
    }

    /// <summary>Lists all pending staff join/invite requests for the shop. (Owner only)</summary>
    [HttpGet("api/shops/{shopId:int}/staff/pending")]
    [ProducesResponseType(typeof(ApiResponse<List<StaffResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<StaffResponseDto>>>> GetPendingRequests(int shopId, CancellationToken cancellationToken)
    {
        var ownerId = GetCurrentUserId();
        var pending = await _staffService.GetPendingRequestsAsync(shopId, ownerId, cancellationToken);
        return Ok(ApiResponse<List<StaffResponseDto>>.Ok(pending));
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
