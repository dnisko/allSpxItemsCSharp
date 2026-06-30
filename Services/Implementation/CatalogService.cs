using AutoMapper;
using Common.Responses;
using DataAccess.Interfaces;
using DTOs;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;

namespace Services.Implementation
{
    public class CatalogService : ICatalogService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CatalogService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<CustomResponse<List<CatalogDto>>> GetCatalogAsync()
        {
            var products = await _productRepository
                .Query()
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                .ToListAsync();

            var catalog = products
                .SelectMany(p => p.ProductCategories)
                .GroupBy(pc => pc.Category)
                .Select(g => new CatalogDto
                {
                    CategoryId = g.Key.Id,
                    Title = g.Key.Title,

                    Products = _mapper.Map<List<ProductDto>>(
                        g.Select(pc => pc.Product).Distinct().ToList()
                    )
                })
                .ToList();

            return CustomResponse<List<CatalogDto>>.Success(catalog);
        }

    }
}
