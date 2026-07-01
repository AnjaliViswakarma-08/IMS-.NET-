using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(product => product.ProductId);
        builder.Property(product => product.ProductName).HasMaxLength(150).IsRequired();
        builder.Property(product => product.Description).HasMaxLength(500).IsRequired();
        builder.Property(product => product.Price).HasPrecision(18, 2);
        builder.Property(product => product.QuantityInStock).IsRequired();
        builder.Property(product => product.CreatedDate).IsRequired();

        builder.HasOne(product => product.Supplier)
            .WithMany(supplier => supplier.Products)
            .HasForeignKey(product => product.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(product => product.ProductName).IsUnique();
    }
}
