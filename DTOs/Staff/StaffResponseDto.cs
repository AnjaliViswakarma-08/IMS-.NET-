namespace IMS.DTOs.Staff;

public sealed class StaffResponseDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string UserEmail { get; set; } = string.Empty;

    public int ShopId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime RequestedDate { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public DateTime? LeftDate { get; set; }
}
