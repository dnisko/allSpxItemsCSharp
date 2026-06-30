using Common.Responses;
using DomainModels;
using DTOs.Pagination;
using System.Linq.Expressions;

namespace DataAccess.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T> GetByIdAsync(long id);
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(long id);

        Task<PaginatedResult<T>> GetPagedAsync(BasePaginationParams paginationParams);
        Task UpsertRangeAsync(IEnumerable<T> entities);

        IQueryable<T> Query();

        Task AddRangeAsync(IEnumerable<T> entities);
        Task DeleteAllAsync();
    }
}
