using IMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class OtpVerificationConfiguration : IEntityTypeConfiguration<OtpVerification>
{
    public void Configure(EntityTypeBuilder<OtpVerification> builder)
    {
        builder.HasKey(otp => otp.Id);
        builder.Property(otp => otp.OtpCode).HasMaxLength(6).IsRequired();
        builder.Property(otp => otp.ExpiresAt).IsRequired();
        builder.Property(otp => otp.IsUsed).IsRequired();
        builder.Property(otp => otp.CreatedAt).IsRequired();
        builder.HasIndex(otp => new { otp.UserId, otp.IsUsed });

        builder.HasOne(otp => otp.User)
            .WithMany()
            .HasForeignKey(otp => otp.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
