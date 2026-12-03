using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(
    ProductService _productService,
    CategoryService _categoryService,
    SupplierService _supplierService)
    : ControllerBase
{
    // 1. Get all products
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Product>>> Get()
    {
        var products = await _productService.GetAllProductAsync();

        if (products.Count > 0)
        {
            return Ok(products);
        }

        return NoContent();
    }

    // 2. Get product by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> Get(int id)
    {
        var product =
            await _productService.GetProductDetailsAsync(id);

        if (product != null)
        {
            return Ok(product);
        }

        return NotFound(new
        {
            Message = "Product not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Product>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var products =
                await _productService.GetPagedProductAsync(parameters);

            return Ok(products);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Register product
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Product>> Post(Product product)
    {
        var category =
            await _categoryService.GetCategoryDetailsAsync(
                product.CategoryId);

        if (category == null)
        {
            return BadRequest(new
            {
                Message = "Invalid Category ID!"
            });
        }

        var supplier =
            await _supplierService.GetSupplierDetailsAsync(
                product.SupplierId);

        if (supplier == null)
        {
            return BadRequest(new
            {
                Message = "Invalid Supplier ID!"
            });
        }

        if (product.UnitPrice <= 0 || product.StockQuantity < 0)
        {
            return BadRequest(new
            {
                Message = "Invalid product price or stock quantity!"
            });
        }

        // Use existing database entities
        product.Category = category;
        product.Supplier = supplier;

        int result =
            await _productService.RegisterProduct(product);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = product.Id },
                new
                {
                    product.Id,
                    product.ProductName,
                    product.UnitPrice,
                    product.StockQuantity,
                    product.CategoryId,
                    product.SupplierId
                });
        }

        return BadRequest(new
        {
            Message = "Product registration failed!"
        });
    }

    // 5. Update product
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut]
    public async Task<ActionResult> Put(Product product)
    {
        var existingProduct =
            await _productService.GetProductDetailsAsync(product.Id);

        if (existingProduct == null)
        {
            return NotFound(new
            {
                Message = "Product not found!"
            });
        }

        var category =
            await _categoryService.GetCategoryDetailsAsync(
                product.CategoryId);

        if (category == null)
        {
            return BadRequest(new
            {
                Message = "Invalid Category ID!"
            });
        }

        var supplier =
            await _supplierService.GetSupplierDetailsAsync(
                product.SupplierId);

        if (supplier == null)
        {
            return BadRequest(new
            {
                Message = "Invalid Supplier ID!"
            });
        }

        if (product.UnitPrice <= 0 || product.StockQuantity < 0)
        {
            return BadRequest(new
            {
                Message = "Invalid product price or stock quantity!"
            });
        }

        existingProduct.ProductName = product.ProductName;
        existingProduct.UnitPrice = product.UnitPrice;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.CategoryId = product.CategoryId;
        existingProduct.SupplierId = product.SupplierId;
        existingProduct.Category = category;
        existingProduct.Supplier = supplier;

        await _productService.ModifyProduct(existingProduct);

        return NoContent();
    }

    // 6. Delete product
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result = await _productService.DeleteProduct(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound(new
        {
            Message = "Product not found!"
        });
    }
}