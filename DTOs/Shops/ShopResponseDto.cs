namespace IMS.DTOs.Shops;

public sealed class ShopResponseDto
{
    public int ShopId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string GstIn { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? Phone { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    public string OwnerName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? ShopCode { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ApprovedDate { get; set; }
}
