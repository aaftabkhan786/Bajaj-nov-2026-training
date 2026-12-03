using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShippersController(ShipperService _shipperService)
    : ControllerBase
{
    // 1. Get all shippers
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Shipper>>> Get()
    {
        var shippers = await _shipperService.GetAllShipperAsync();

        if (shippers.Count > 0)
        {
            return Ok(shippers);
        }

        return NoContent();
    }

    // 2. Get shipper by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Shipper>> Get(int id)
    {
        var shipper =
            await _shipperService.GetShipperDetailsAsync(id);

        if (shipper != null)
        {
            return Ok(shipper);
        }

        return NotFound(new
        {
            Message = "Shipper not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Shipper>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var shippers =
                await _shipperService.GetPagedShipperAsync(parameters);

            return Ok(shippers);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Register shipper
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Shipper>> Post(Shipper shipper)
    {
        int result =
            await _shipperService.RegisterShipper(shipper);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = shipper.Id },
                shipper);
        }

        return BadRequest(new
        {
            Message = "Shipper registration failed! Please retry."
        });
    }

    // 5. Update shipper
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut]
    public async Task<ActionResult> Put(Shipper shipper)
    {
        var existingShipper =
            await _shipperService.GetShipperDetailsAsync(shipper.Id);

        if (existingShipper == null)
        {
            return NotFound(new
            {
                Message = "Shipper not found!"
            });
        }

        existingShipper.CompanyName = shipper.CompanyName;
        existingShipper.Phone = shipper.Phone;

        await _shipperService.ModifyShipper(existingShipper);

        return NoContent();
    }

    // 6. Delete shipper
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result = await _shipperService.DeleteShipper(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound(new
        {
            Message = "Shipper not found!"
        });
    }
}