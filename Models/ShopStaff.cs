namespace IMS.Models;

public sealed class ShopStaff
{
    public int Id { get; set; }

    public int ShopId { get; set; }

    public int UserId { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime RequestedDate { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public DateTime? LeftDate { get; set; }

    public Shop? Shop { get; set; }

    public User? User { get; set; }
}
