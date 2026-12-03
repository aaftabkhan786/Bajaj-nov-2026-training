using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PO.Entities;

public class Category
{
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Category Name is required")]
    public string CategoryName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [MaxLength(300, ErrorMessage = "Description cannot exceed 300 characters")]
    public string? Description { get; set; }

    //public ICollection<Product> Products { get; set; } = new List<Product>();
}
