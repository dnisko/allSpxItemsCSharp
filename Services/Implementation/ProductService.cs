using AutoMapper;
using Common.Responses;
using DataAccess.Interfaces;
using DomainModels;
using DTOs;
using DTOs.Pagination;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Interfaces;

namespace Services.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository productRepository,
            ILogger<ProductService> logger,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<CustomResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductPaginationParams paginationParams)
        {
            try
            {
                //var products = await _productRepository.GetAllAsync();

                //var pagedItems = products
                //    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                //    .Take(paginationParams.PageSize)
                //    .ToList();

                //var mapped = _mapper.Map<List<ProductDto>>(pagedItems);

                //var result = new PaginatedResult<ProductDto>(
                //    mapped,
                //    products.Count(),
                //    paginationParams.PageNumber,
                //    paginationParams.PageSize);

                //return CustomResponse<PaginatedResult<ProductDto>>.Success(result);

                var query = _productRepository.Query()
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category);

                var total = await query.CountAsync();

                var paged = await query
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .ToListAsync();

                var mapped = _mapper.Map<List<ProductDto>>(paged);

                return CustomResponse<PaginatedResult<ProductDto>>.Success(new PaginatedResult<ProductDto>(
                    mapped, total, paginationParams.PageNumber, paginationParams.PageSize));

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                return CustomResponse<PaginatedResult<ProductDto>>
                    .Fail("An error occurred while retrieving products");
            }
        }

        public async Task<CustomResponse<ProductDto>> GetProductByIdAsync(long productId)
        {
            try
            {
                //var product = await _productRepository.GetByIdAsync(productId);


                var product = await _productRepository.Query()
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.ProductCategories)
                        .ThenInclude(pc => pc.Category)
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null)
                {
                    return CustomResponse<ProductDto>.Fail("Product not found");
                }

                var mapped = _mapper.Map<ProductDto>(product);

                return CustomResponse<ProductDto>.Success(mapped);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product by id");
                return CustomResponse<ProductDto>.Fail("An error occurred while retrieving product");
            }
        }

        public async Task<CustomResponse<PaginatedResult<ProductDto>>> GetProductsByCategoryAsync(long categoryId, ProductPaginationParams paginationParams)
        {
            try
            {
                //var products = await _productRepository.GetAllAsync(p =>
                //    p.ProductCategories.Any(pc => pc.CategoryId == categoryId));
                var products = _productRepository.Query()
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.ProductCategories)
                        .ThenInclude(pc => pc.Category)
                    .Where(p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId));

                var total = products.Count();

                var paged = products
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .ToList();

                var mapped = _mapper.Map<List<ProductDto>>(paged);

                var result = new PaginatedResult<ProductDto>(
                    mapped,
                    total,
                    paginationParams.PageNumber,
                    paginationParams.PageSize
                );

                return CustomResponse<PaginatedResult<ProductDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products by category");
                throw;
            }
        }

        public async Task<CustomResponse<PaginatedResult<ProductDto>>> SearchProductsAsync(ProductPaginationParams paginationParams)
        {
            try
            {
                //var query = await _productRepository.GetAllAsync();

                //if (!string.IsNullOrWhiteSpace(paginationParams.Query))
                //{
                //    var q = paginationParams.Query.ToLower();

                //    query = query.Where(p =>
                //        p.Title.ToLower().Contains(q) ||
                //        p.Handle.ToLower().Contains(q) ||
                //        p.Description.ToLower().Contains(q) ||
                //        p.Tags.Any(t => t.ToLower().Contains(q))
                //    );
                //}
                IQueryable<Product> query = _productRepository.Query()
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Include(p => p.ProductCategories)
                        .ThenInclude(pc => pc.Category);

                if (!string.IsNullOrWhiteSpace(paginationParams.Query))
                {
                    var q = paginationParams.Query.ToLower();

                    query = query.Where(p =>
                        p.Title.ToLower().Contains(q) ||
                        p.Handle.ToLower().Contains(q) ||
                        p.Description.ToLower().Contains(q) ||
                        p.Tags.Any(t => t.ToLower().Contains(q))
                    );
                }

                var total = query.Count();

                var paged = query
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .ToList();

                var mapped = _mapper.Map<List<ProductDto>>(paged);

                var result = new PaginatedResult<ProductDto>(
                    mapped,
                    total,
                    paginationParams.PageNumber,
                    paginationParams.PageSize
                );

                return CustomResponse<PaginatedResult<ProductDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                throw;
            }
        }
    }
}