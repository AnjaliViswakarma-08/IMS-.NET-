using AutoMapper;
using IMS.Data;
using IMS.DTOs.Suppliers;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;

namespace IMS.Services;

public sealed class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IMapper _mapper;
    private readonly TenantDbContext _dbContext;
    private readonly IActivityLogService _activityLogService;
    private readonly ShopContext _shopContext;

    public SupplierService(
        ISupplierRepository supplierRepository,
        IMapper mapper,
        TenantDbContext dbContext,
        IActivityLogService activityLogService,
        ShopContext shopContext)
    {
        _supplierRepository = supplierRepository;
        _mapper = mapper;
        _dbContext = dbContext;
        _activityLogService = activityLogService;
        _shopContext = shopContext;
    }

    public async Task<List<SupplierResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var suppliers = await _supplierRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<SupplierResponseDto>>(suppliers);
    }

    public async Task<SupplierResponseDto> GetByIdAsync(int supplierId, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier {supplierId} was not found.");

        return _mapper.Map<SupplierResponseDto>(supplier);
    }

    public async Task<SupplierResponseDto> CreateAsync(SupplierCreateDto dto, CancellationToken cancellationToken)
    {
        if (await _supplierRepository.EmailExistsAsync(dto.Email, null, cancellationToken))
        {
            throw new ConflictException("Supplier email already exists.");
        }

        var supplier = _mapper.Map<Supplier>(dto);
        await _supplierRepository.AddAsync(supplier, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _activityLogService.LogAsync(
            _shopContext.ShopId,
            _shopContext.UserId,
            "Create Supplier",
            $"Created supplier '{supplier.SupplierName}' with Email: '{supplier.Email}'",
            cancellationToken);

        return _mapper.Map<SupplierResponseDto>(supplier);
    }

    public async Task<SupplierResponseDto> UpdateAsync(int supplierId, SupplierUpdateDto dto, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier {supplierId} was not found.");

        if (await _supplierRepository.EmailExistsAsync(dto.Email, supplierId, cancellationToken))
        {
            throw new ConflictException("Supplier email already exists.");
        }

        var oldName = supplier.SupplierName;
        _mapper.Map(dto, supplier);
        _supplierRepository.Update(supplier);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _activityLogService.LogAsync(
            _shopContext.ShopId,
            _shopContext.UserId,
            "Update Supplier",
            $"Updated supplier '{oldName}' (ID: {supplierId}) to name '{supplier.SupplierName}'",
            cancellationToken);

        return _mapper.Map<SupplierResponseDto>(supplier);
    }

    public async Task DeleteAsync(int supplierId, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier {supplierId} was not found.");

        var name = supplier.SupplierName;
        _supplierRepository.Remove(supplier);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _activityLogService.LogAsync(
            _shopContext.ShopId,
            _shopContext.UserId,
            "Delete Supplier",
            $"Deleted supplier '{name}' (ID: {supplierId})",
            cancellationToken);
    }
}
