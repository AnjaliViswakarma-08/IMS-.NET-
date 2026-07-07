using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class ShopStaffConfiguration : IEntityTypeConfiguration<ShopStaff>
{
    public void Configure(EntityTypeBuilder<ShopStaff> builder)
    {
        builder.HasKey(staff => staff.Id);
        builder.Property(staff => staff.Status).HasMaxLength(20).IsRequired();
        builder.Property(staff => staff.RequestedDate).IsRequired();

        builder.HasIndex(staff => new { staff.ShopId, staff.UserId });

        builder.HasOne(staff => staff.Shop)
            .WithMany(shop => shop.Staff)
            .HasForeignKey(staff => staff.ShopId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(staff => staff.User)
            .WithMany()
            .HasForeignKey(staff => staff.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
