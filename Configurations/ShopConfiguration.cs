using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class ShopConfiguration : IEntityTypeConfiguration<Shop>
{
    public void Configure(EntityTypeBuilder<Shop> builder)
    {
        builder.HasKey(shop => shop.ShopId);

        // Required fields
        builder.Property(shop => shop.ShopName).HasMaxLength(200).IsRequired();
        builder.Property(shop => shop.Address).HasMaxLength(500).IsRequired();
        builder.Property(shop => shop.GstIn).HasMaxLength(15).IsRequired();

        // Optional fields
        builder.Property(shop => shop.Email).HasMaxLength(200);
        builder.Property(shop => shop.Website).HasMaxLength(300);
        builder.Property(shop => shop.Phone).HasMaxLength(20);
        builder.Property(shop => shop.Description).HasMaxLength(1000);
        builder.Property(shop => shop.Category).HasMaxLength(100);

        // System fields
        builder.Property(shop => shop.Status).HasMaxLength(20).IsRequired();
        builder.Property(shop => shop.DatabaseName).HasMaxLength(100);
        builder.Property(shop => shop.ShopCode).HasMaxLength(20);
        builder.Property(shop => shop.CreatedDate).IsRequired();

        // Unique constraints
        builder.HasIndex(shop => shop.OwnerId).IsUnique();
        builder.HasIndex(shop => shop.ShopCode).IsUnique().HasFilter("[ShopCode] IS NOT NULL");
        builder.HasIndex(shop => shop.GstIn).IsUnique();
    }
}
