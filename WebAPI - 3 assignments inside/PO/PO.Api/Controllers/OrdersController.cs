using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController(
    OrderService _orderService,
    CustomerService _customerService,
    EmployeeService _employeeService)
    : ControllerBase
{
    // 1. Get all orders
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Order>>> Get()
    {
        var orders = await _orderService.GetAllOrderAsync();

        if (orders.Count > 0)
        {
            return Ok(orders);
        }

        return NoContent();
    }

    // 2. Get order by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> Get(int id)
    {
        var order =
            await _orderService.GetOrderDetailsAsync(id);

        if (order != null)
        {
            return Ok(order);
        }

        return NotFound(new
        {
            Message = "Order not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Order>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var orders =
                await _orderService.GetPagedOrderAsync(parameters);

            return Ok(orders);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost]
    public async Task<ActionResult<Order>> Post(
    [FromQuery] int customerId,
    [FromQuery] int employeeId)
    {
        var customer =
            await _customerService.GetCustomerDetailsAsync(customerId);

        if (customer == null)
        {
            return BadRequest("Invalid Customer ID!");
        }

        var employee =
            await _employeeService.GetEmployeeDetailsAsync(employeeId);

        if (employee == null)
        {
            return BadRequest("Invalid Employee ID!");
        }

        var order = new Order
        {
            CustomerId = customerId,
            EmployeeId = employeeId,
            OrderDate = DateTime.Now,
            Status = "Pending",
            ShipperId = null
        };

        int result = await _orderService.RegisterOrder(order);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = order.Id },
                new
                {
                    order.Id,
                    order.CustomerId,
                    order.EmployeeId,
                    order.OrderDate,
                    order.Status
                });
        }

        return BadRequest("Order creation failed!");
    }
}