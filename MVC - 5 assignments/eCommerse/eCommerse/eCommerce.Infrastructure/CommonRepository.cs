//using eCommerce.Application.Contracts;
//using eCommerce.Dal;
//using Microsoft.EntityFrameworkCore;

//namespace eCommerce.Infrastructure;

//public class CommonRepository<T> : ICommonRepository<T> where T : class
//{
//    private readonly ECommerceDbContext _dbContext;

//    public CommonRepository(ECommerceDbContext dbContext)
//    {
//        _dbContext = dbContext;
//    }
//    public async Task<List<T>> GetAllAsync()
//    {
//        return await _dbContext.Set<T>().ToListAsync();
//    }

//    public async Task<T> GetByIdAsync(int id)
//    {
//        return await _dbContext.Set<T>().FindAsync(id);
//    }

//    public async Task InsertAsync(T item)
//    {
//        await _dbContext.Set<T>().AddAsync(item);
//    }

//    public async Task UpdateAsync(T item)
//    {
//        _dbContext.Entry(item).State = EntityState.Modified;
//    }
//    public async Task DeleteAsync(T item)
//    {
//        _dbContext.Set<T>().Remove(item);
//    }

//}

using eCommerce.Application.Contracts;
using eCommerce.Dal;
using Microsoft.EntityFrameworkCore;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly ECommerceDbContext _dbContext;

    public CommonRepository(ECommerceDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    // caching
    public async Task<List<T>> GetAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
    }
    public async Task<T> GetByIdAsync(int id)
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

    public IQueryable<T> GetQueryable()
    {
        return _dbContext.Set<T>().AsNoTracking();
    }
}