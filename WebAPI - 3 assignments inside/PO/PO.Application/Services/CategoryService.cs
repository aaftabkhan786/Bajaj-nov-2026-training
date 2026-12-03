using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class CategoryService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoryService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<Category>> GetAllCategoryAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category> GetCategoryDetailsAsync(int CategoryId)
    {
        return await _categoryRepository.GetByIdAsync(CategoryId);
    }

    public async Task<int> RegisterCategory(Category item)
    {
        return await _categoryRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyCategory(Category item)
    {
        return await _categoryRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteCategory(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Category>> GetPagedCategoryAsync(
    PaginationParams parameters)
    {
        return await _categoryRepository.GetPagedAsync(parameters);
    }
}
