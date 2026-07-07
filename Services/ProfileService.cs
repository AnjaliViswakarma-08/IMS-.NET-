using IMS.Data;
using IMS.DTOs.Profile;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Services;

public sealed class ProfileService : IProfileService
{
    private readonly AppDbContext _dbContext;

    public ProfileService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ProfileResponseDto> GetProfileAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var ownedShopId = await _dbContext.Shops
            .Where(s => s.OwnerId == userId && s.Status == "Approved")
            .Select(s => (int?)s.ShopId)
            .FirstOrDefaultAsync(cancellationToken);

        var staffShopIds = await _dbContext.ShopStaff
            .Where(ss => ss.UserId == userId && ss.Status == "Active")
            .Select(ss => ss.ShopId)
            .ToListAsync(cancellationToken);

        return new ProfileResponseDto
        {
            UserId = user.UserId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Age = user.Profile?.Age,
            Gender = user.Profile?.Gender,
            Address = user.Profile?.Address,
            Phone = user.Profile?.Phone,
            OwnedShopId = ownedShopId,
            StaffShopIds = staffShopIds
        };
    }

    public async Task<ProfileResponseDto> UpdateProfileAsync(int userId, ProfileUpdateDto dto, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (user.Profile is null)
        {
            user.Profile = new UserProfile
            {
                UserId = userId,
                Age = dto.Age,
                Gender = dto.Gender,
                Address = dto.Address,
                Phone = dto.Phone,
                UpdatedAt = DateTime.UtcNow
            };
        }
        else
        {
            if (dto.Age.HasValue) user.Profile.Age = dto.Age;
            if (dto.Gender is not null) user.Profile.Gender = dto.Gender;
            if (dto.Address is not null) user.Profile.Address = dto.Address;
            if (dto.Phone is not null) user.Profile.Phone = dto.Phone;
            user.Profile.UpdatedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetProfileAsync(userId, cancellationToken);
    }
}
