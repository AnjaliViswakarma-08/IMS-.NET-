using IMS.DTOs.Profile;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    /// <summary>Gets the current user's profile, including optional fields and associated shop context.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ProfileResponseDto>>> GetProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var profile = await _profileService.GetProfileAsync(userId, cancellationToken);
        return Ok(ApiResponse<ProfileResponseDto>.Ok(profile));
    }

    /// <summary>Updates the current user's optional profile fields (age, gender, address, phone).</summary>
    [HttpPut]
    [ProducesResponseType(typeof(ApiResponse<ProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ProfileResponseDto>>> UpdateProfile([FromBody] ProfileUpdateDto dto, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var profile = await _profileService.UpdateProfileAsync(userId, dto, cancellationToken);
        return Ok(ApiResponse<ProfileResponseDto>.Ok(profile, "Profile updated successfully."));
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
