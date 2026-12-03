using PO.Application.Contracts;
using PO.Entities;

namespace PO.Application.Services;

public class CategoryService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoryService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }


    public async Task<List<Category>> GetAllCategories()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category> GetCategoryDetails(int categoryId)
    {
        return await _categoryRepository.GetDetailsAsync(categoryId);
    }

    public async Task<int> RegisterCategory(Category item)
    {
        await _categoryRepository.InsertAsync(item);
        return await _categoryRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyCategory(Category item)
    {
        await _categoryRepository.UpdateAsync(item);
        return await _categoryRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteCategory(Category item)
    {
        await _categoryRepository.DeleteAsync(item);
        return await _categoryRepository.SaveChangesAsync();
    }

    //public Task<int> SaveChangesAsync()
    //{

    //}

}
