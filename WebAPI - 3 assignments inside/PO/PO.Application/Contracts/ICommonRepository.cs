
using PO.Models;

namespace PO.Application.Contracts;

public interface ICommonRepository<T>
{
    Task<List<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<int> AddAsync(T entity);
    Task<int> UpdateAsync(T entity);
    Task<int> DeleteAsync(int id);
    Task<PagedResult<T>> GetPagedAsync(
        PaginationParams parameters);
}
