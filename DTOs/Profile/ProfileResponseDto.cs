namespace IMS.DTOs.Profile;

public sealed class ProfileResponseDto
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public int? OwnedShopId { get; set; }

    public List<int> StaffShopIds { get; set; } = new();
}
