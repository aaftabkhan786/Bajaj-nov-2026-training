using System;
using System.Collections.Generic;
using System.Text;

namespace eCommerce.Domain.ViewModels;

public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();

    public int TotalRecords { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling((double)TotalRecords / PageSize);

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}