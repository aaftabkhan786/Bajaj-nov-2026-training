
using BA.Application.Constraints;
using BA.DAL;
using Microsoft.EntityFrameworkCore;

namespace BA.Repository;

public class CommonRepository<T> : ICommonRepository<T> where T : class
{
    private readonly BankDbContext _dbContext;

    public CommonRepository(BankDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET ALL RECORDS
    public async Task<List<T>> GetAllAsync()
    {
        return await _dbContext.Set<T>().ToListAsync();
    }

    // GET RECORD BY ID
    public async Task<T?> GetDetailsAsync(int id)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }

    // INSERT RECORD
   
    public async Task InsertAsync(T item)
    {
        await _dbContext.Set<T>().AddAsync(item);
    }
    // UPDATE RECORD
    public Task UpdateAsync(T item)
    {
        _dbContext.Entry(item).State = EntityState.Modified;

        return Task.CompletedTask;
    }

    // DELETE RECORD
    public Task DeleteAsync(T item)
    {
        _dbContext.Set<T>().Remove(item);

        return Task.CompletedTask;
    }

    // SAVE CHANGES TO DATABASE
    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

  
}
