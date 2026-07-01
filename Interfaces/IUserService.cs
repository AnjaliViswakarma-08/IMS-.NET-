using IMS.DTOs.Users;

namespace IMS.Interfaces;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<UserResponseDto> GetByIdAsync(int userId, CancellationToken cancellationToken);

    Task<UserResponseDto> CreateAsync(UserCreateDto dto, CancellationToken cancellationToken);

    Task<UserResponseDto> UpdateAsync(int userId, UserUpdateDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int userId, CancellationToken cancellationToken);
}
