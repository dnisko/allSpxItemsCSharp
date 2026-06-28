using Common.Responses;
using DTOs;
using DTOs.Pagination;
namespace Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CustomResponse<PaginatedResult<CategoryDto>>> GetAllCategoriesAsync(CategoryPaginationParams paginationParams);
    }
}
