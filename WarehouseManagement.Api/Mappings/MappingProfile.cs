using AutoMapper;
using WarehouseManagement.Api.Models;
using WarehouseManagement.Api.ViewModels;

namespace WarehouseManagement.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductViewModel>();
        CreateMap<Supplier, SupplierViewModel>();
    }
}