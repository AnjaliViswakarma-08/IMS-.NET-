using IMS.DTOs.Suppliers;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers;

[ApiController]
[Route("api/inventory/suppliers")]
[Authorize]
public sealed class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    /// <summary>Gets all suppliers for the shop.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<SupplierResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<SupplierResponseDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var suppliers = await _supplierService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<List<SupplierResponseDto>>.Ok(suppliers));
    }

    /// <summary>Gets a supplier by ID for the shop.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SupplierResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SupplierResponseDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<SupplierResponseDto>.Ok(supplier));
    }

    /// <summary>Creates a new supplier for the shop.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SupplierResponseDto>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<SupplierResponseDto>>> Create([FromBody] SupplierCreateDto dto, CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = supplier.SupplierId }, ApiResponse<SupplierResponseDto>.Ok(supplier, "Supplier created successfully."));
    }

    /// <summary>Updates a supplier for the shop.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SupplierResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SupplierResponseDto>>> Update(int id, [FromBody] SupplierUpdateDto dto, CancellationToken cancellationToken)
    {
        var supplier = await _supplierService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<SupplierResponseDto>.Ok(supplier, "Supplier updated successfully."));
    }

    /// <summary>Deletes a supplier from the shop.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<string>>> Delete(int id, CancellationToken cancellationToken)
    {
        await _supplierService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse<string>.Ok(null, "Supplier deleted successfully."));
    }
}
