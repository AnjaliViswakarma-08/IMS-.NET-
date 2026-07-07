namespace IMS.DTOs.Auth;

public sealed class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public bool IsAdmin { get; set; }

    public int? OwnedShopId { get; set; }

    public List<int> StaffShopIds { get; set; } = new();
}
