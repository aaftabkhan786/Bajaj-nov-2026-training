
namespace BA.Application.Constraints;

public interface ICommonRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();

    Task<T?> GetDetailsAsync(int id);

    Task InsertAsync(T item);

    Task UpdateAsync(T item);

    Task DeleteAsync(T item);

    Task<int> SaveChangesAsync();
}
