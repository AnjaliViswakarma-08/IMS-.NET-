using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.UserId);
        builder.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.LastName).HasMaxLength(100).IsRequired();
        builder.Property(user => user.Email).HasMaxLength(200).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(500).IsRequired();
        builder.Property(user => user.IsEmailVerified).IsRequired();
        builder.Property(user => user.IsAdmin).IsRequired();
        builder.Property(user => user.CreatedDate).IsRequired();
        builder.HasIndex(user => user.Email).IsUnique();

        builder.HasOne(user => user.Profile)
            .WithOne(profile => profile.User)
            .HasForeignKey<UserProfile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(user => user.OwnedShop)
            .WithOne(shop => shop.Owner)
            .HasForeignKey<Shop>(shop => shop.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
