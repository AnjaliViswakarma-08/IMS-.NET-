namespace IMS.Models.Reports;

public sealed class SupplierOrderReportResult
{
    public string SupplierName { get; set; } = string.Empty;

    public int TotalQuantityOrdered { get; set; }

    public decimal TotalOrderValue { get; set; }
}
