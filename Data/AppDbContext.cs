using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<OtpVerification> OtpVerifications => Set<OtpVerification>();

    public DbSet<Shop> Shops => Set<Shop>();

    public DbSet<ShopStaff> ShopStaff => Set<ShopStaff>();

    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply only central DB configurations
        modelBuilder.ApplyConfiguration(new Configurations.UserConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.UserProfileConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.OtpVerificationConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ShopConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ShopStaffConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ActivityLogConfiguration());
    }
}
