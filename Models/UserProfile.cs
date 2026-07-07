namespace IMS.Models;

public sealed class UserProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }
}
