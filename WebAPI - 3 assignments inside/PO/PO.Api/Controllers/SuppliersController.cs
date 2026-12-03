using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SuppliersController(SupplierService _supplierService)
    : ControllerBase
{
    // 1. Get all suppliers
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Supplier>>> Get()
    {
        var suppliers = await _supplierService.GetAllSupplierAsync();

        if (suppliers.Count > 0)
        {
            return Ok(suppliers);
        }

        return NoContent();
    }

    // 2. Get supplier by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Supplier>> Get(int id)
    {
        var supplier =
            await _supplierService.GetSupplierDetailsAsync(id);

        if (supplier != null)
        {
            return Ok(supplier);
        }

        return NotFound(new
        {
            Message = "Supplier not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Supplier>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var suppliers =
                await _supplierService.GetPagedSupplierAsync(parameters);

            return Ok(suppliers);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Register supplier
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Supplier>> Post(Supplier supplier)
    {
        int result =
            await _supplierService.RegisterSupplier(supplier);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = supplier.Id },
                supplier);
        }

        return BadRequest(new
        {
            Message = "Supplier registration failed! Please retry."
        });
    }

    // 5. Update supplier
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut]
    public async Task<ActionResult> Put(Supplier supplier)
    {
        var existingSupplier =
            await _supplierService.GetSupplierDetailsAsync(supplier.Id);

        if (existingSupplier == null)
        {
            return NotFound(new
            {
                Message = "Supplier not found!"
            });
        }

        existingSupplier.SupplierName = supplier.SupplierName;
        existingSupplier.Phone = supplier.Phone;
        existingSupplier.Address = supplier.Address;

        await _supplierService.ModifySupplier(existingSupplier);

        return NoContent();
    }

    // 6. Delete supplier
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result = await _supplierService.DeleteSupplier(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound(new
        {
            Message = "Supplier not found!"
        });
    }
}