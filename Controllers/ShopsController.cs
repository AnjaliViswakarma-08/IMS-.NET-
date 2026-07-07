using IMS.DTOs.Shops;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IMS.Controllers;

[ApiController]
[Route("api/shops")]
[Authorize]
public sealed class ShopsController : ControllerBase
{
    private readonly IShopService _shopService;

    public ShopsController(IShopService shopService)
    {
        _shopService = shopService;
    }

    /// <summary>Submits an application to create a new shop. Verified users only. Maximum 1 shop per user.</summary>
    [HttpPost("apply")]
    [ProducesResponseType(typeof(ApiResponse<ShopResponseDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ShopResponseDto>>> Apply([FromBody] ShopApplyDto dto, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var shop = await _shopService.ApplyAsync(userId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = shop.ShopId }, ApiResponse<ShopResponseDto>.Ok(shop, "Shop application submitted successfully."));
    }

    /// <summary>Gets details of the shop owned by the current user.</summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(ApiResponse<ShopResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopResponseDto>>> GetMy(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var shop = await _shopService.GetMyShopAsync(userId, cancellationToken);
        return Ok(ApiResponse<ShopResponseDto>.Ok(shop));
    }

    /// <summary>Searches for an approved shop using its unique Shop Code.</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<ShopResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopResponseDto>>> SearchByCode([FromQuery] string code, CancellationToken cancellationToken)
    {
        var shop = await _shopService.SearchByShopCodeAsync(code, cancellationToken);
        if (shop is null)
        {
            return NotFound(ApiResponse<ShopResponseDto>.Fail($"Shop with code '{code}' was not found."));
        }
        return Ok(ApiResponse<ShopResponseDto>.Ok(shop));
    }

    /// <summary>Gets details of a specific shop by its ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ShopResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopResponseDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var shop = await _shopService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<ShopResponseDto>.Ok(shop));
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
