namespace IMS.Models;

public sealed class ActivityLog
{
    public int Id { get; set; }

    public int ShopId { get; set; }

    public int UserId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string Details { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    public Shop? Shop { get; set; }

    public User? User { get; set; }
}
