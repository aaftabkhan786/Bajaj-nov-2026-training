using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Domain.ViewModels;
public class ProductFilterModel
{
    public string? SortBy { get; set; }
    // Filtering
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public double? MinPrice { get; set; }

    public double? MaxPrice { get; set; }

    public string? Gender { get; set; }

    public string? ShoeType { get; set; }

    // Pagination
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 8;
}