using AutoMapper;
using Common.Responses;
using DataAccess.Interfaces;
using DTOs;
using DTOs.Pagination;
using Services.Interfaces;

namespace Services.Implementation
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        private readonly IMapper _mapper;

        public CategoryService(
            ICategoryRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<Common.Responses.CustomResponse<Common.Responses.PaginatedResult<CategoryDto>>> GetAllCategoriesAsync(CategoryPaginationParams paginationParams)
        {
            var categories = await _repo.GetPagedAsync(paginationParams);

            var mapped = _mapper.Map<List<CategoryDto>>(categories.Items);

            var result = new PaginatedResult<CategoryDto>(
                mapped,
                categories.TotalRecords,
                categories.PageNumber,
                categories.PageSize);

            return CustomResponse<PaginatedResult<CategoryDto>>.Success(result);
        }
    }
}
