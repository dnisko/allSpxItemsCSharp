using AutoMapper;
using Common.Responses;
using DataAccess.Interfaces;
using DTOs;
using DTOs.Pagination;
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

        public async Task<CustomResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(
            ProductPaginationParams paginationParams)
        {
            try
            {
                var products = await _productRepository.GetAllAsync();

                var pagedItems = products
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .ToList();

                var mapped = _mapper.Map<List<ProductDto>>(pagedItems);

                var result = new PaginatedResult<ProductDto>(
                    mapped,
                    products.Count(),
                    paginationParams.PageNumber,
                    paginationParams.PageSize);

                return CustomResponse<PaginatedResult<ProductDto>>.Success(result);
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
                var product = await _productRepository.GetByIdAsync(productId);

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
                return CustomResponse<ProductDto>
                    .Fail("An error occurred while retrieving product");
            }
        }

        public async Task<CustomResponse<PaginatedResult<ProductDto>>> GetProductsByCategoryAsync(
            string categoryTag,
            ProductPaginationParams paginationParams)
        {
            try
            {
                var products = await _productRepository.GetAllAsync(
                    p => p.Tags.Contains(categoryTag));

                var pagedItems = products
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize)
                    .ToList();

                var mapped = _mapper.Map<List<ProductDto>>(pagedItems);

                var result = new PaginatedResult<ProductDto>(
                    mapped,
                    products.Count(),
                    paginationParams.PageNumber,
                    paginationParams.PageSize);

                return CustomResponse<PaginatedResult<ProductDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products by category");
                return CustomResponse<PaginatedResult<ProductDto>>
                    .Fail("An error occurred while retrieving products");
            }
        }

        public async Task<CustomResponse<PaginatedResult<ProductDto>>> SearchProduct(
            string searchParams)
        {
            try
            {
                var products = await _productRepository.GetAllAsync();

                var filtered = products.Where(p =>
                    p.Title.Contains(searchParams, StringComparison.OrdinalIgnoreCase) ||
                    p.Description.Contains(searchParams, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var mapped = _mapper.Map<List<ProductDto>>(filtered);

                var result = new PaginatedResult<ProductDto>(
                    mapped,
                    filtered.Count,
                    1,
                    filtered.Count);

                return CustomResponse<PaginatedResult<ProductDto>>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                return CustomResponse<PaginatedResult<ProductDto>>
                    .Fail("An error occurred while searching products");
            }
        }
    }
}