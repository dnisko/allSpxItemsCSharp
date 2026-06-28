using Common.Helpers;
using Common.Responses;
using DataAccess.Interfaces;
using DomainModels;
using DTOs.Pagination;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccess.Implementation
{
    //public class Repository<T> : IRepository<T> where T : BaseEntity
    //{
    //    private readonly DbContext _context;
    //    protected readonly DbSet<T> _table;

    //    public Repository(DbContext context)
    //    {
    //        _context = context;
    //        _table = context.Set<T>();
    //    }
    //    public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null)
    //    {
    //        IQueryable<T> query = _table.AsNoTracking();

    //        if (filter != null)
    //            query = query.Where(filter);

    //        return await query.ToListAsync();
    //    }

    //    public async Task<T?> GetByIdAsync(long id)
    //    {
    //        return await _table.FindAsync(id);
    //    }
    //    public async Task AddAsync(T entity)
    //    {
    //        _table.Add(entity);
    //        await _context.SaveChangesAsync();
    //    }

    //    public async Task DeleteAsync(long id)
    //    {
    //        var entity = await GetByIdAsync(id);
    //        if (entity == null) return;

    //        _table.Remove(entity);

    //        //entity.IsDeleted = true;
    //        //entity.DeletedOn = DateTime.UtcNow;
    //        await _context.SaveChangesAsync();
    //    }

    //    public async Task UpdateAsync(T entity)
    //    {
    //        _table.Update(entity);
    //        await _context.SaveChangesAsync();
    //    }
    //    public async Task<PaginatedResult<T>> GetPagedAsync(BasePaginationParams paginationParams)
    //    {
    //        //return await PaginationHelper.ApplyPaginationAsync(_table.AsQueryable(), paginationParams);
    //        return await PaginationHelper.ApplyPaginationAsync(_table.AsNoTracking(), paginationParams);
    //    }

    //    public async Task UpsertRangeAsync(IEnumerable<T> entities)
    //    {
    //        foreach (var entity in entities)
    //        {
    //            var existing = await _table.FindAsync(entity.Id);

    //            if (existing == null)
    //            {
    //                _table.Add(entity);
    //            }
    //            else
    //            {
    //                _context.Entry(existing).CurrentValues.SetValues(entity);
    //            }
    //        }

    //        await _context.SaveChangesAsync();
    //    }
    //}

    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly SpxDbContext _context;
        protected readonly DbSet<T> _table;

        public Repository(SpxDbContext context)
        {
            _context = context;
            _table = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null)
        {
            IQueryable<T> query = _table.AsNoTracking();

            if (filter != null)
                query = query.Where(filter);

            return await query.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(long id)
        {
            return await _table.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            _table.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _table.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _table.FindAsync(id);
            if (entity == null) return;

            _table.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<PaginatedResult<T>> GetPagedAsync(BasePaginationParams paginationParams)
        {
            return await PaginationHelper.ApplyPaginationAsync(
                _table.AsNoTracking(),
                paginationParams);
        }

        public async Task UpsertRangeAsync(IEnumerable<T> entities)
        {
            var ids = entities.Select(x => x.Id).ToList();

            var existingEntities = await _table
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            foreach (var entity in entities)
            {
                var existing = existingEntities.FirstOrDefault(x => x.Id == entity.Id);

                if (existing == null)
                {
                    _table.Add(entity);
                }
                else
                {
                    _context.Entry(existing).CurrentValues.SetValues(entity);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
