using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.HasKey(log => log.Id);
        builder.Property(log => log.Action).HasMaxLength(100).IsRequired();
        builder.Property(log => log.Details).HasMaxLength(1000).IsRequired();
        builder.Property(log => log.Timestamp).IsRequired();

        builder.HasIndex(log => new { log.ShopId, log.Timestamp });

        builder.HasOne(log => log.Shop)
            .WithMany()
            .HasForeignKey(log => log.ShopId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(log => log.User)
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
