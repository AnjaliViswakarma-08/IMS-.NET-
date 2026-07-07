using IMS.DTOs.Profile;

namespace IMS.Interfaces;

public interface IProfileService
{
    Task<ProfileResponseDto> GetProfileAsync(int userId, CancellationToken cancellationToken);

    Task<ProfileResponseDto> UpdateProfileAsync(int userId, ProfileUpdateDto dto, CancellationToken cancellationToken);
}
