using AppProduct.dtos.Products;
using AppProduct.Entity;
using AutoMapper;

namespace AbpProject;

public class AbpProjectApplicationAutoMapperProfile : Profile
{
    public AbpProjectApplicationAutoMapperProfile()
    {
        CreateMap<Product, ProductDto>();
        CreateMap<CreateProductDto, Product>();
    }
}
