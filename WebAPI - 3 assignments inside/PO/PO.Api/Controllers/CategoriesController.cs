using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController(CategoryService _categoryService)
    : ControllerBase
{
    // Get all categories
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Category>>> Get()
    {
        var categories =
            await _categoryService.GetAllCategoryAsync();

        if (categories.Count > 0)
        {
            return Ok(categories);
        }

        return NoContent();
    }

    // Get category by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> Get(int id)
    {
        var category =
            await _categoryService.GetCategoryDetailsAsync(id);

        if (category != null)
        {
            return Ok(category);
        }

        return NotFound(new
        {
            Message = "Category not found!"
        });
    }

    // Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Category>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var categories =
                await _categoryService.GetPagedCategoryAsync(parameters);

            return Ok(categories);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // Create category
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Category>> Post(Category category)
    {
        int result =
            await _categoryService.RegisterCategory(category);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = category.Id },
                category);
        }

        return BadRequest(new
        {
            Message = "Category creation failed!"
        });
    }

    // Update category
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut]
    public async Task<ActionResult> Put(Category category)
    {
        var existingCategory =
            await _categoryService.GetCategoryDetailsAsync(category.Id);

        if (existingCategory == null)
        {
            return NotFound(new
            {
                Message = "Category not found!"
            });
        }

        existingCategory.CategoryName = category.CategoryName;
        existingCategory.Description = category.Description;

        await _categoryService.ModifyCategory(existingCategory);

        return NoContent();
    }

    // Delete category
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result =
            await _categoryService.DeleteCategory(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound(new
        {
            Message = "Category not found!"
        });
    }
}