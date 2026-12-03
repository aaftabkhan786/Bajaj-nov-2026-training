using eCommerce.Application.Contracts;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Application.Services;

public class ProductService
{
    private readonly ICommonRepository<Product> _productsRepository;

    public ProductService(ICommonRepository<Product> productsRepository)
    {
        _productsRepository = productsRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productsRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetailsAsync(int productId)
    {
        return await _productsRepository.GetByIdAsync(productId);
    }

    //public async Task<int> RegisterProduct(Product item)
    //{
    //    await _productsRepository.InsertAsync(item);
    //    return await _productsRepository.SaveChangesAsync();
    //}

    //public async Task<int> ModifyProduct(Product item)
    //{
    //    await _productsRepository.UpdateAsync(item);
    //    return await _productsRepository.SaveChangesAsync();
    //}

    //public async Task<int> DeleteProduct(Product item)
    //{
    //    await _productsRepository.DeleteAsync(item);
    //    return await _productsRepository.SaveChangesAsync();
    //}

    public async Task<PaginatedResult<Product>> GetFilteredProductsAsync(
    ProductFilterModel filter)
    {
        var query = _productsRepository
         .GetQueryable()
         .Include(p => p.Category)
         .AsQueryable();

        // 1. Search by product name
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(p =>
                p.ProductName.Contains(filter.Search));
        }

        // 2. Filter by category
        if (filter.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == filter.CategoryId.Value);
        }

        // 3. Filter by minimum price
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.UnitPrice >= filter.MinPrice.Value);
        }

        // 4. Filter by maximum price
        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.UnitPrice <= filter.MaxPrice.Value);
        }

        // 5. Filter by gender
        if (!string.IsNullOrWhiteSpace(filter.Gender))
        {
            query = query.Where(p =>
                p.Gender == filter.Gender);
        }

        // 6. Filter by shoe type
        if (!string.IsNullOrWhiteSpace(filter.ShoeType))
        {
            query = query.Where(p =>
                p.ShoeType == filter.ShoeType);
        }

        // 7. Validate pagination parameters
        int pageNumber = Math.Max(1, filter.PageNumber);
        int pageSize = Math.Clamp(filter.PageSize, 1, 100);

        // 8. Count filtered records
        int totalRecords = await query.CountAsync();

        int totalPages = (int)Math.Ceiling(
            (double)totalRecords / pageSize);

        pageNumber = Math.Min(pageNumber, Math.Max(1, totalPages));

        // 9. Apply sorting and pagination
        //var products = await query
        //    .OrderBy(p => p.ProductId)
        //    .Skip((pageNumber - 1) * pageSize)
        //    .Take(pageSize)
        //    .ToListAsync();

        // Apply sorting
        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.UnitPrice)
                                .ThenBy(p => p.ProductId),

            "price_desc" => query.OrderByDescending(p => p.UnitPrice)
                                 .ThenBy(p => p.ProductId),

            "name_asc" => query.OrderBy(p => p.ProductName)
                               .ThenBy(p => p.ProductId),

            "name_desc" => query.OrderByDescending(p => p.ProductName)
                                .ThenBy(p => p.ProductId),

            "discount_desc" => query.OrderByDescending(p => p.Discount)
                                    .ThenBy(p => p.ProductId),

            _ => query.OrderBy(p => p.ProductId)
        };

        // Apply pagination
        var products = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // 10. Return paginated result
        return new PaginatedResult<Product>
        {
            Items = products,
            TotalRecords = totalRecords,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}
