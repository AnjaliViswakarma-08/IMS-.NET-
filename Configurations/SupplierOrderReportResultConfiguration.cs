using IMS.Models.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Configurations;

public sealed class SupplierOrderReportResultConfiguration : IEntityTypeConfiguration<SupplierOrderReportResult>
{
    public void Configure(EntityTypeBuilder<SupplierOrderReportResult> builder)
    {
        builder.HasNoKey();
        builder.ToView(null);
        builder.Property(result => result.SupplierName).HasMaxLength(150);
        builder.Property(result => result.TotalOrderValue).HasPrecision(18, 2);
    }
}
