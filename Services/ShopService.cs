using IMS.Data;
using IMS.DTOs.Shops;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace IMS.Services;

public sealed class ShopService : IShopService
{
    private readonly AppDbContext _dbContext;
    private readonly ITenantService _tenantService;

    public ShopService(AppDbContext dbContext, ITenantService tenantService)
    {
        _dbContext = dbContext;
        _tenantService = tenantService;
    }

    public async Task<ShopResponseDto> ApplyAsync(int userId, ShopApplyDto dto, CancellationToken cancellationToken)
    {
        // Enforce 1 shop per user
        if (await _dbContext.Shops.AnyAsync(s => s.OwnerId == userId, cancellationToken))
        {
            throw new ConflictException("You already have a shop application. One shop per user is allowed.");
        }

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (!user.IsEmailVerified)
        {
            throw new ForbiddenException("Please verify your email before applying for a shop.");
        }

        var shop = new Shop
        {
            ShopName = dto.ShopName,
            Address = dto.Address,
            GstIn = dto.GstIn,
            Email = dto.Email,
            Website = dto.Website,
            Phone = dto.Phone,
            Description = dto.Description,
            Category = dto.Category,
            OwnerId = userId,
            Status = "Pending",
            CreatedDate = DateTime.UtcNow
        };

        await _dbContext.Shops.AddAsync(shop, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(shop, user);
    }

    public async Task<ShopResponseDto> ApproveAsync(int shopId, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .Include(s => s.Owner)
            .FirstOrDefaultAsync(s => s.ShopId == shopId, cancellationToken)
            ?? throw new NotFoundException($"Shop {shopId} not found.");

        if (shop.Status != "Pending")
        {
            throw new ConflictException($"Shop is already {shop.Status}.");
        }

        shop.Status = "Approved";
        shop.ShopCode = GenerateShopCode();
        shop.ApprovedDate = DateTime.UtcNow;

        await _tenantService.CreateShopDatabaseAsync(shop, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(shop, shop.Owner!);
    }

    public async Task<ShopResponseDto> RejectAsync(int shopId, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .Include(s => s.Owner)
            .FirstOrDefaultAsync(s => s.ShopId == shopId, cancellationToken)
            ?? throw new NotFoundException($"Shop {shopId} not found.");

        if (shop.Status != "Pending")
        {
            throw new ConflictException($"Shop is already {shop.Status}.");
        }

        shop.Status = "Rejected";
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(shop, shop.Owner!);
    }

    public async Task<List<ShopResponseDto>> GetAllPendingAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Shops
            .Include(s => s.Owner)
            .Where(s => s.Status == "Pending")
            .OrderBy(s => s.CreatedDate)
            .Select(s => MapToDto(s, s.Owner!))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ShopResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Shops
            .Include(s => s.Owner)
            .OrderByDescending(s => s.CreatedDate)
            .Select(s => MapToDto(s, s.Owner!))
            .ToListAsync(cancellationToken);
    }

    public async Task<ShopResponseDto> GetMyShopAsync(int userId, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .Include(s => s.Owner)
            .FirstOrDefaultAsync(s => s.OwnerId == userId, cancellationToken)
            ?? throw new NotFoundException("You don't have a shop.");

        return MapToDto(shop, shop.Owner!);
    }

    public async Task<ShopResponseDto> GetByIdAsync(int shopId, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .Include(s => s.Owner)
            .FirstOrDefaultAsync(s => s.ShopId == shopId, cancellationToken)
            ?? throw new NotFoundException($"Shop {shopId} not found.");

        return MapToDto(shop, shop.Owner!);
    }

    public async Task<ShopResponseDto?> SearchByShopCodeAsync(string shopCode, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .Include(s => s.Owner)
            .FirstOrDefaultAsync(s => s.ShopCode == shopCode && s.Status == "Approved", cancellationToken);

        return shop is null ? null : MapToDto(shop, shop.Owner!);
    }

    private static ShopResponseDto MapToDto(Shop shop, User owner) => new()
    {
        ShopId = shop.ShopId,
        ShopName = shop.ShopName,
        Address = shop.Address,
        GstIn = shop.GstIn,
        Email = shop.Email,
        Website = shop.Website,
        Phone = shop.Phone,
        Description = shop.Description,
        Category = shop.Category,
        OwnerName = $"{owner.FirstName} {owner.LastName}",
        Status = shop.Status,
        ShopCode = shop.ShopCode,
        CreatedDate = shop.CreatedDate,
        ApprovedDate = shop.ApprovedDate
    };

    private static string GenerateShopCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var bytes = RandomNumberGenerator.GetBytes(6);
        var code = new char[6];
        for (var i = 0; i < 6; i++)
        {
            code[i] = chars[bytes[i] % chars.Length];
        }
        return $"SHOP-{new string(code)}";
    }
}
