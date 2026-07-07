using IMS.Data;
using IMS.DTOs.Profile;
using IMS.DTOs.Shops;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
[AdminAuthorize]
public sealed class AdminController : ControllerBase
{
    private readonly AppDbContext _centralDb;
    private readonly IShopService _shopService;

    public AdminController(AppDbContext centralDb, IShopService shopService)
    {
        _centralDb = centralDb;
        _shopService = shopService;
    }

    /// <summary>Lists all registered users on the platform. (Admin only)</summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(ApiResponse<List<ProfileResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ProfileResponseDto>>>> GetUsers(CancellationToken cancellationToken)
    {
        var users = await _centralDb.Users
            .Include(u => u.Profile)
            .OrderBy(u => u.UserId)
            .ToListAsync(cancellationToken);

        var response = new List<ProfileResponseDto>();
        foreach (var u in users)
        {
            var ownedShopId = await _centralDb.Shops
                .Where(s => s.OwnerId == u.UserId && s.Status == "Approved")
                .Select(s => (int?)s.ShopId)
                .FirstOrDefaultAsync(cancellationToken);

            var staffShopIds = await _centralDb.ShopStaff
                .Where(ss => ss.UserId == u.UserId && ss.Status == "Active")
                .Select(ss => ss.ShopId)
                .ToListAsync(cancellationToken);

            response.Add(new ProfileResponseDto
            {
                UserId = u.UserId,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Age = u.Profile?.Age,
                Gender = u.Profile?.Gender,
                Address = u.Profile?.Address,
                Phone = u.Profile?.Phone,
                OwnedShopId = ownedShopId,
                StaffShopIds = staffShopIds
            });
        }

        return Ok(ApiResponse<List<ProfileResponseDto>>.Ok(response));
    }

    /// <summary>Lists all shop applications in the platform. (Admin only)</summary>
    [HttpGet("shops")]
    [ProducesResponseType(typeof(ApiResponse<List<ShopResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ShopResponseDto>>>> GetShops(CancellationToken cancellationToken)
    {
        var shops = await _shopService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<List<ShopResponseDto>>.Ok(shops));
    }

    /// <summary>Lists pending shop applications. (Admin only)</summary>
    [HttpGet("shops/pending")]
    [ProducesResponseType(typeof(ApiResponse<List<ShopResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ShopResponseDto>>>> GetPendingShops(CancellationToken cancellationToken)
    {
        var shops = await _shopService.GetAllPendingAsync(cancellationToken);
        return Ok(ApiResponse<List<ShopResponseDto>>.Ok(shops));
    }

    /// <summary>Approves a pending shop application, generating a code and creating its isolated DB. (Admin only)</summary>
    [HttpPost("shops/{id:int}/approve")]
    [ProducesResponseType(typeof(ApiResponse<ShopResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopResponseDto>>> ApproveShop(int id, CancellationToken cancellationToken)
    {
        var shop = await _shopService.ApproveAsync(id, cancellationToken);
        return Ok(ApiResponse<ShopResponseDto>.Ok(shop, "Shop application has been approved. Isolated database provisioned."));
    }

    /// <summary>Rejects a pending shop application. (Admin only)</summary>
    [HttpPost("shops/{id:int}/reject")]
    [ProducesResponseType(typeof(ApiResponse<ShopResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopResponseDto>>> RejectShop(int id, CancellationToken cancellationToken)
    {
        var shop = await _shopService.RejectAsync(id, cancellationToken);
        return Ok(ApiResponse<ShopResponseDto>.Ok(shop, "Shop application has been rejected."));
    }
}
