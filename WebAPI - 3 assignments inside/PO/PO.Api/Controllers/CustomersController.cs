using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController(CustomerService _customerService)
    : ControllerBase
{
    // 1. Get all customers
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Customer>>> Get()
    {
        var customers = await _customerService.GetAllCustomerAsync();

        if (customers.Count > 0)
        {
            return Ok(customers);
        }

        return NoContent();
    }

    // 2. Get customer by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> Get(int id)
    {
        var customer =
            await _customerService.GetCustomerDetailsAsync(id);

        if (customer != null)
        {
            return Ok(customer);
        }

        return NotFound(new
        {
            Message = "Customer not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Customer>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var customers =
                await _customerService.GetPagedCustomersAsync(parameters);

            return Ok(customers);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Register customer
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Customer>> Post(Customer customer)
    {
        int result =
            await _customerService.RegisterCustomer(customer);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = customer.Id},
                customer);
        }

        return BadRequest(new
        {
            Message = "Customer registration failed! Please retry."
        });
    }

    // 5. Modify customer
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut]
    public async Task<ActionResult> Put(Customer customer)
    {
        var existingCustomer =
            await _customerService.GetCustomerDetailsAsync(
                customer.Id);

        if (existingCustomer == null)
        {
            return NotFound(new
            {
                Message = "Customer not found!"
            });
        }

        existingCustomer.Name = customer.Name;
        existingCustomer.Email = customer.Email;
        existingCustomer.Phone = customer.Phone;
        existingCustomer.Address = customer.Address;

        await _customerService.ModifyCustomer(existingCustomer);

        return NoContent();
    }

    // 6. Delete customer
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        int result = await _customerService.DeleteCustomer(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound(new
        {
            Message = "Customer not found!"
        });
    }
}