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

                    // 🔥 IMPORTANT: handle navigation properties manually
                    UpdateCollections(existing, entity);
                }
            }

            await _context.SaveChangesAsync();
        }

        private void UpdateCollections<T>(T existing, T incoming) where T : class
        {
            var type = typeof(T);

            foreach (var nav in type.GetProperties()
                .Where(p => typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType)
                            && p.PropertyType != typeof(string)))
            {
                var existingValue = nav.GetValue(existing) as System.Collections.IList;
                var incomingValue = nav.GetValue(incoming) as System.Collections.IList;

                if (existingValue == null || incomingValue == null)
                    continue;

                existingValue.Clear();

                foreach (var item in incomingValue)
                {
                    existingValue.Add(item);
                }
            }
        }

        public IQueryable<T> Query()
        {
            return _table.AsQueryable();
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _table.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllAsync()
        {
            _table.RemoveRange(_table);
            await _context.SaveChangesAsync();
        }
    }
}
