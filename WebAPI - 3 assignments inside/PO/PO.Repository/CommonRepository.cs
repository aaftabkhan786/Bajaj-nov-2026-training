using PO.Dal;
using Microsoft.EntityFrameworkCore;
using PO.Application.Contracts;
using PO.Models;

namespace PO.Repository;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly PoDbContext _dbContext;

    public CommonRepository(PoDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    // caching
    public async Task<List<T>> GetAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
    }
    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }
    public async Task<int> AddAsync(T entity)
    {
        await _dbContext.Set<T>().AddAsync(entity);
        return await _dbContext.SaveChangesAsync();
    }
    public async Task<int> UpdateAsync(T entity)
    {
        _dbContext.Entry(entity).State = EntityState.Modified;
        return await _dbContext.SaveChangesAsync();
    }
    public async Task<int> DeleteAsync(int id)
    {
        var entity = await _dbContext.Set<T>().FindAsync(id);
        if (entity == null)
        {
            return 0;
        }
        _dbContext.Set<T>().Remove(entity);
        return await _dbContext.SaveChangesAsync();
    }

    //Task<PagedResult<T>> ICommonRepository<T>.GetPagedAsync(PaginationParams parameters)
    //{
    //    //throw new NotImplementedException();
    //}
    public async Task<PagedResult<T>> GetPagedAsync(
    PaginationParams parameters)
    {
        IQueryable<T> query = _dbContext.Set<T>().AsNoTracking();

        // 1. Count total records
        int totalRecords = await query.CountAsync();

        // 2. Dynamic sorting
        query = parameters.IsDescending
            ? query.OrderByDescending(e =>
                EF.Property<object>(e, parameters.SortBy))
            : query.OrderBy(e =>
                EF.Property<object>(e, parameters.SortBy));

        // 3. Pagination
        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        // 4. Return paginated result
        return new PagedResult<T>
        {
            Items = items,
            TotalRecords = totalRecords,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }
}
