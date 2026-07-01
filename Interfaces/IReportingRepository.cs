using IMS.DTOs.Reports;

namespace IMS.Interfaces;

public interface IReportingRepository
{
    Task<List<SupplierOrderReportDto>> GetSupplierOrderReportAsync(CancellationToken cancellationToken);
}
