using IMS.Data;
using IMS.DTOs.Staff;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Services;

public sealed class StaffService : IStaffService
{
    private readonly AppDbContext _dbContext;

    public StaffService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<StaffResponseDto> RequestJoinAsync(int userId, StaffJoinRequestDto dto, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .FirstOrDefaultAsync(s => s.ShopCode == dto.ShopCode && s.Status == "Approved", cancellationToken)
            ?? throw new NotFoundException("Shop not found or not approved.");

        if (shop.OwnerId == userId)
        {
            throw new ConflictException("You are the owner of this shop.");
        }

        var existing = await _dbContext.ShopStaff
            .FirstOrDefaultAsync(ss => ss.ShopId == shop.ShopId && ss.UserId == userId && ss.Status != "Left", cancellationToken);

        if (existing is not null)
        {
            throw new ConflictException($"You already have a {existing.Status.ToLower()} membership for this shop.");
        }

        var staffRecord = new ShopStaff
        {
            ShopId = shop.ShopId,
            UserId = userId,
            Status = "Pending",
            RequestedDate = DateTime.UtcNow
        };

        await _dbContext.ShopStaff.AddAsync(staffRecord, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await BuildResponseAsync(staffRecord.Id, cancellationToken);
    }

    public async Task<StaffResponseDto> InviteAsync(int shopId, int ownerId, StaffInviteDto dto, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .FirstOrDefaultAsync(s => s.ShopId == shopId && s.OwnerId == ownerId, cancellationToken)
            ?? throw new ForbiddenException("You are not the owner of this shop.");

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User with this email not found.");

        if (user.UserId == ownerId)
        {
            throw new ConflictException("You cannot invite yourself.");
        }

        var existing = await _dbContext.ShopStaff
            .FirstOrDefaultAsync(ss => ss.ShopId == shopId && ss.UserId == user.UserId && ss.Status != "Left", cancellationToken);

        if (existing is not null)
        {
            throw new ConflictException($"This user already has a {existing.Status.ToLower()} membership for your shop.");
        }

        var staffRecord = new ShopStaff
        {
            ShopId = shopId,
            UserId = user.UserId,
            Status = "Pending",
            RequestedDate = DateTime.UtcNow
        };

        await _dbContext.ShopStaff.AddAsync(staffRecord, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await BuildResponseAsync(staffRecord.Id, cancellationToken);
    }

    public async Task<StaffResponseDto> ApproveAsync(int requestId, int ownerId, CancellationToken cancellationToken)
    {
        var staffRecord = await _dbContext.ShopStaff
            .Include(ss => ss.Shop)
            .FirstOrDefaultAsync(ss => ss.Id == requestId, cancellationToken)
            ?? throw new NotFoundException("Staff request not found.");

        if (staffRecord.Shop!.OwnerId != ownerId)
        {
            throw new ForbiddenException("You are not the owner of this shop.");
        }

        if (staffRecord.Status != "Pending")
        {
            throw new ConflictException($"This request is already {staffRecord.Status.ToLower()}.");
        }

        staffRecord.Status = "Active";
        staffRecord.ApprovedDate = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await BuildResponseAsync(requestId, cancellationToken);
    }

    public async Task<StaffResponseDto> RejectAsync(int requestId, int ownerId, CancellationToken cancellationToken)
    {
        var staffRecord = await _dbContext.ShopStaff
            .Include(ss => ss.Shop)
            .FirstOrDefaultAsync(ss => ss.Id == requestId, cancellationToken)
            ?? throw new NotFoundException("Staff request not found.");

        if (staffRecord.Shop!.OwnerId != ownerId)
        {
            throw new ForbiddenException("You are not the owner of this shop.");
        }

        if (staffRecord.Status != "Pending")
        {
            throw new ConflictException($"This request is already {staffRecord.Status.ToLower()}.");
        }

        _dbContext.ShopStaff.Remove(staffRecord);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new StaffResponseDto { Id = requestId, Status = "Rejected" };
    }

    public async Task LeaveAsync(int shopId, int userId, CancellationToken cancellationToken)
    {
        var staffRecord = await _dbContext.ShopStaff
            .FirstOrDefaultAsync(ss => ss.ShopId == shopId && ss.UserId == userId && ss.Status == "Active", cancellationToken)
            ?? throw new NotFoundException("Active staff membership not found.");

        staffRecord.Status = "Left";
        staffRecord.LeftDate = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<StaffResponseDto>> GetShopStaffAsync(int shopId, CancellationToken cancellationToken)
    {
        return await _dbContext.ShopStaff
            .Include(ss => ss.User)
            .Include(ss => ss.Shop)
            .Where(ss => ss.ShopId == shopId && ss.Status == "Active")
            .OrderBy(ss => ss.ApprovedDate)
            .Select(ss => new StaffResponseDto
            {
                Id = ss.Id,
                UserId = ss.UserId,
                UserName = $"{ss.User!.FirstName} {ss.User.LastName}",
                UserEmail = ss.User.Email,
                ShopId = ss.ShopId,
                ShopName = ss.Shop!.ShopName,
                Status = ss.Status,
                RequestedDate = ss.RequestedDate,
                ApprovedDate = ss.ApprovedDate,
                LeftDate = ss.LeftDate
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<StaffResponseDto>> GetPendingRequestsAsync(int shopId, int ownerId, CancellationToken cancellationToken)
    {
        var shop = await _dbContext.Shops
            .FirstOrDefaultAsync(s => s.ShopId == shopId && s.OwnerId == ownerId, cancellationToken)
            ?? throw new ForbiddenException("You are not the owner of this shop.");

        return await _dbContext.ShopStaff
            .Include(ss => ss.User)
            .Include(ss => ss.Shop)
            .Where(ss => ss.ShopId == shopId && ss.Status == "Pending")
            .OrderBy(ss => ss.RequestedDate)
            .Select(ss => new StaffResponseDto
            {
                Id = ss.Id,
                UserId = ss.UserId,
                UserName = $"{ss.User!.FirstName} {ss.User.LastName}",
                UserEmail = ss.User.Email,
                ShopId = ss.ShopId,
                ShopName = ss.Shop!.ShopName,
                Status = ss.Status,
                RequestedDate = ss.RequestedDate,
                ApprovedDate = ss.ApprovedDate,
                LeftDate = ss.LeftDate
            })
            .ToListAsync(cancellationToken);
    }

    private async Task<StaffResponseDto> BuildResponseAsync(int staffId, CancellationToken cancellationToken)
    {
        var record = await _dbContext.ShopStaff
            .Include(ss => ss.User)
            .Include(ss => ss.Shop)
            .FirstAsync(ss => ss.Id == staffId, cancellationToken);

        return new StaffResponseDto
        {
            Id = record.Id,
            UserId = record.UserId,
            UserName = $"{record.User!.FirstName} {record.User.LastName}",
            UserEmail = record.User.Email,
            ShopId = record.ShopId,
            ShopName = record.Shop!.ShopName,
            Status = record.Status,
            RequestedDate = record.RequestedDate,
            ApprovedDate = record.ApprovedDate,
            LeftDate = record.LeftDate
        };
    }
}
