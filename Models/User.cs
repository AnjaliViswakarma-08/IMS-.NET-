namespace IMS.Models;

public sealed class User
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsEmailVerified { get; set; }

    public bool IsAdmin { get; set; }

    public DateTime CreatedDate { get; set; }

    public UserProfile? Profile { get; set; }

    public Shop? OwnedShop { get; set; }
}
