using AutoMapper;
using IMS.Data;
using IMS.DTOs.Products;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;

namespace IMS.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IMapper _mapper;
    private readonly TenantDbContext _dbContext;
    private readonly IActivityLogService _activityLogService;
    private readonly ShopContext _shopContext;

    public ProductService(
        IProductRepository productRepository,
        ISupplierRepository supplierRepository,
        IMapper mapper,
        TenantDbContext dbContext,
        IActivityLogService activityLogService,
        ShopContext shopContext)
    {
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
        _mapper = mapper;
        _dbContext = dbContext;
        _activityLogService = activityLogService;
        _shopContext = shopContext;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<ProductResponseDto> GetByIdAsync(int productId, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdWithSupplierAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Product {productId} was not found.");

        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto, CancellationToken cancellationToken)
    {
        if (dto.Price <= 0)
        {
            throw new InvalidOperationException("Price must be greater than zero.");
        }

        if (dto.QuantityInStock < 0)
        {
            throw new InvalidOperationException("Quantity cannot be negative.");
        }

        var supplier = await _supplierRepository.GetByIdAsync(dto.SupplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier {dto.SupplierId} was not found.");

        var product = _mapper.Map<Product>(dto);
        product.CreatedDate = DateTime.UtcNow;
        product.Supplier = supplier;

        await _productRepository.AddAsync(product, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _activityLogService.LogAsync(
            _shopContext.ShopId,
            _shopContext.UserId,
            "Create Product",
            $"Created product '{product.ProductName}' (Price: {product.Price}, Quantity: {product.QuantityInStock})",
            cancellationToken);

        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> UpdateAsync(int productId, ProductUpdateDto dto, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Product {productId} was not found.");

        if (dto.Price <= 0)
        {
            throw new InvalidOperationException("Price must be greater than zero.");
        }

        if (dto.QuantityInStock < 0)
        {
            throw new InvalidOperationException("Quantity cannot be negative.");
        }

        var supplier = await _supplierRepository.GetByIdAsync(dto.SupplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier {dto.SupplierId} was not found.");

        var oldName = product.ProductName;
        _mapper.Map(dto, product);
        product.SupplierId = supplier.SupplierId;
        _productRepository.Update(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var refreshed = await _productRepository.GetByIdWithSupplierAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Product {productId} was not found.");

        await _activityLogService.LogAsync(
            _shopContext.ShopId,
            _shopContext.UserId,
            "Update Product",
            $"Updated product '{oldName}' (ID: {productId}) to name '{product.ProductName}'",
            cancellationToken);

        return _mapper.Map<ProductResponseDto>(refreshed);
    }

    public async Task DeleteAsync(int productId, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException($"Product {productId} was not found.");

        var name = product.ProductName;
        _productRepository.Remove(product);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _activityLogService.LogAsync(
            _shopContext.ShopId,
            _shopContext.UserId,
            "Delete Product",
            $"Deleted product '{name}' (ID: {productId})",
            cancellationToken);
    }
}
