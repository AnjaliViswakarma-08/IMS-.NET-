namespace IMS.Helpers;

public sealed class ShopContext
{
    public int ShopId { get; set; }
    public int UserId { get; set; }
    public bool IsOwner { get; set; }
}
