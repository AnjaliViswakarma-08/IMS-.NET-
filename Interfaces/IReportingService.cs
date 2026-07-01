using IMS.DTOs.Reports;

namespace IMS.Interfaces;

public interface IReportingService
{
    Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken);
}
