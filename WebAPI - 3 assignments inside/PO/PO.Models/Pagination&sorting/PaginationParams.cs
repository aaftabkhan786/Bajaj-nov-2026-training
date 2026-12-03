using System;
using System.Collections.Generic;
using System.Text;

namespace PO.Models;

public class PaginationParams
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string SortBy { get; set; } = "Id";

    public bool IsDescending { get; set; } = false;
}
