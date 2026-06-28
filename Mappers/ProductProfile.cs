using AutoMapper;
using DomainModels;
using DTOs;

namespace Mappers
{
    public class ProductProfile : Profile
    {
        public ProductProfile() 
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.MapFrom(src =>
                        src.Images.FirstOrDefault() != null
                            ? src.Images.First().Src
                            : null))
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src =>
                        src.Variants.FirstOrDefault() != null
                            ? src.Variants.First().Price
                            : 0))
                .ForMember(dest => dest.Categories,
                    opt => opt.MapFrom(src => src.Tags));
        }
    }
}
