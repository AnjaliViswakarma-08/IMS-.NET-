using IMS.DTOs.Reports;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers;

[ApiController]
[Route("api/inventory/reports")]
[Authorize]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportingService _reportingService;

    public ReportsController(IReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    /// <summary>Gets the supplier order summary report for the shop.</summary>
    [HttpGet("supplier-orders")]
    [ProducesResponseType(typeof(ApiResponse<List<SupplierOrderReportDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<SupplierOrderReportDto>>>> GetSupplierOrders(CancellationToken cancellationToken)
    {
        var report = await _reportingService.GetSupplierOrderReportAsync(cancellationToken);
        return Ok(ApiResponse<List<SupplierOrderReportDto>>.Ok(report));
    }
}
