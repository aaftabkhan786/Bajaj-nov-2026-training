using eCommerce.Application.Contracts;
using eCommerce.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Application.Services;

public class CategoryService
{
    private readonly ICommonRepository<Category> _categoriesRepository;

    public CategoryService(ICommonRepository<Category> categoriesRepository)
    {
        _categoriesRepository = categoriesRepository;
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _categoriesRepository.GetAllAsync();
    }

    public async Task<Category> GetCategoryDetailsAsync(int categoryId)
    {
        return await _categoriesRepository.GetByIdAsync(categoryId);
    }
}
