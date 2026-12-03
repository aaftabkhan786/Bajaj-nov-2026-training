using PO.Application.Contracts;
using PO.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Application.Services;

public class ProductService
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<Product>> GetAllProductAsync()
    {
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetailsAsync(int ProductId)
    {
        return await _productRepository.GetByIdAsync(ProductId);
    }

    public async Task<int> RegisterProduct(Product item)
    {
        return await _productRepository.AddAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> ModifyProduct(Product item)
    {
        return await _productRepository.UpdateAsync(item);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<int> DeleteProduct(int id)
    {
        return await _productRepository.DeleteAsync(id);
        //return await _customerRepository.SaveChangesAsync();
    }

    public async Task<PagedResult<Product>> GetPagedProductAsync(
    PaginationParams parameters)
    {
        return await _productRepository.GetPagedAsync(parameters);
    }
}
