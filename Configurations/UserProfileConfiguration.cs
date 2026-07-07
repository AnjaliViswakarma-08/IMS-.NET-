using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.HasKey(profile => profile.Id);
        builder.Property(profile => profile.Gender).HasMaxLength(20);
        builder.Property(profile => profile.Address).HasMaxLength(250);
        builder.Property(profile => profile.Phone).HasMaxLength(20);
        builder.Property(profile => profile.UpdatedAt).IsRequired();
        builder.HasIndex(profile => profile.UserId).IsUnique();
    }
}
