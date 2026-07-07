namespace IMS.Models;

public sealed class Shop
{
    public int ShopId { get; set; }

    // Required fields
    public string ShopName { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string GstIn { get; set; } = string.Empty;

    // Optional fields
    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? Phone { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    // System fields
    public int OwnerId { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? DatabaseName { get; set; }

    public string? ShopCode { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public User? Owner { get; set; }

    public ICollection<ShopStaff> Staff { get; set; } = new List<ShopStaff>();
}
