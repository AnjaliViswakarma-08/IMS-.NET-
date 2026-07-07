using IMS.Data;
using IMS.DTOs.Reports;
using IMS.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class ReportingRepository : IReportingRepository
{
    private readonly TenantDbContext _dbContext;

    public ReportingRepository(TenantDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken)
    {
        var rows = await _dbContext.SupplierOrderReportResults
            .FromSqlRaw("EXEC dbo.sp_GetSupplierOrderReport")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return rows.Select(row => new SupplierOrderReportDto
        {
            SupplierName = row.SupplierName,
            TotalQuantityOrdered = row.TotalQuantityOrdered,
            TotalOrderValue = row.TotalOrderValue
        }).ToList();
    }
}
