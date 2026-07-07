namespace IMS.DTOs.Shops;

public sealed class ShopApplyDto
{
    // Required
    public string ShopName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string GstIn { get; set; } = string.Empty;

    // Optional
    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? Phone { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }
}
