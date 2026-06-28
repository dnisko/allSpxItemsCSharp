using Common.Responses;
using DomainModels;
using DTOs;
using DTOs.Pagination;

namespace Services.Interfaces
{
    public interface IProductService
    {
        Task<CustomResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductPaginationParams paginationParams);
        Task<CustomResponse<ProductDto>> GetProductByIdAsync(long productId);
        Task<CustomResponse<PaginatedResult<ProductDto>>> GetProductsByCategoryAsync(string categoryTag, ProductPaginationParams paginationParams);
    }
}
