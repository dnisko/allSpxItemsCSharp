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
                // Image
                .ForMember(dest => dest.ImageUrl,
                    opt => opt.MapFrom(src =>
                        src.Images.FirstOrDefault() != null
                            ? src.Images.First().Src
                            : null))

                // Price (safe + meaningful)
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src =>
                        src.Variants.Any()
                            ? src.Variants.Min(v => v.Price)
                            : 0))

                // Categories (REAL RELATIONSHIP)
                .ForMember(dest => dest.Categories,
                    opt => opt.MapFrom(src =>
                        src.ProductCategories.Select(pc => pc.Category.Title)
                    ));
        }
    }
}