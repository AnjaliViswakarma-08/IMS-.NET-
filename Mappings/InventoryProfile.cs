using AutoMapper;
using IMS.DTOs.Orders;
using IMS.DTOs.Products;
using IMS.DTOs.Suppliers;
using IMS.DTOs.Users;
using IMS.Models;

namespace IMS.Mappings;

public sealed class InventoryProfile : Profile
{
    public InventoryProfile()
    {
        CreateMap<User, UserResponseDto>();
        CreateMap<UserCreateDto, User>();
        CreateMap<UserUpdateDto, User>();

        CreateMap<Supplier, SupplierResponseDto>();
        CreateMap<SupplierCreateDto, Supplier>();
        CreateMap<SupplierUpdateDto, Supplier>();

        CreateMap<Product, ProductResponseDto>()
            .ForMember(destination => destination.SupplierName, options => options.MapFrom(source => source.Supplier != null ? source.Supplier.SupplierName : string.Empty));
        CreateMap<ProductCreateDto, Product>();
        CreateMap<ProductUpdateDto, Product>();

        CreateMap<OrderItem, OrderItemResponseDto>()
            .ForMember(destination => destination.ProductName, options => options.MapFrom(source => source.Product != null ? source.Product.ProductName : string.Empty));

        CreateMap<Order, OrderResponseDto>()
            .ForMember(destination => destination.UserName, options => options.MapFrom(source => source.User != null ? $"{source.User.FirstName} {source.User.LastName}" : string.Empty))
            .ForMember(destination => destination.Items, options => options.MapFrom(source => source.OrderItems));
    }
}
