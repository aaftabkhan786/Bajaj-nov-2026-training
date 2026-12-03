using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderDetailsController(
    OrderDetailService _orderDetailService,
    OrderService _orderService,
    ProductService _productService)
    : ControllerBase
{
    // 1. Get all order details
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<OrderDetail>>> Get()
    {
        var details =
            await _orderDetailService.GetAllOrderDetailAsync();

        if (details.Count > 0)
        {
            return Ok(details);
        }

        return NoContent();
    }

    // 2. Get order detail by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetail>> Get(int id)
    {
        var detail =
            await _orderDetailService.GetOrderDetailDetailsAsync(id);

        if (detail != null)
        {
            return Ok(detail);
        }

        return NotFound(new
        {
            Message = "Order detail not found!"
        });
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<OrderDetail>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var details =
                await _orderDetailService
                    .GetPagedOrderDetailAsync(parameters);

            return Ok(details);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Add product to an order
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<ActionResult<OrderDetail>> Post(
    [FromQuery] int orderId,
    [FromQuery] int productId,
    [FromQuery] int quantity)
    {
        // Validate order
        var order =
            await _orderService.GetOrderDetailsAsync(orderId);

        if (order == null)
        {
            return BadRequest("Invalid Order ID!");
        }

        // Only pending orders can be modified
        if (order.Status != "Pending")
        {
            return Conflict("Only pending orders can be modified!");
        }

        // Validate product
        var product =
            await _productService.GetProductDetailsAsync(productId);

        if (product == null)
        {
            return BadRequest("Invalid Product ID!");
        }

        // Validate quantity
        if (quantity <= 0)
        {
            return BadRequest("Quantity must be greater than zero!");
        }

        // Validate available stock
        if (quantity > product.StockQuantity)
        {
            return BadRequest("Insufficient stock!");
        }

        // Check duplicate product
        var allDetails =
            await _orderDetailService.GetAllOrderDetailAsync();

        var existingDetail = allDetails.FirstOrDefault(d =>
            d.OrderId == orderId &&
            d.ProductId == productId);

        if (existingDetail != null)
        {
            return Conflict("Product already exists in this order!");
        }

        // Create OrderDetail entity
        var detail = new OrderDetail
        {
            OrderId = orderId,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = product.UnitPrice
        };

        int result =
            await _orderDetailService.RegisterOrderDetail(detail);

        if (result > 0)
        {
            return CreatedAtAction(
                nameof(Get),
                new { id = detail.Id },
                new
                {
                    detail.Id,
                    detail.OrderId,
                    detail.ProductId,
                    detail.Quantity,
                    detail.UnitPrice,
                    detail.TotalPrice
                });
        }

        return BadRequest("Failed to add product to order!");
    }

    // 5. Update product quantity
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPut("{id:int}/quantity")]
    public async Task<ActionResult> Put(
        int id, [FromQuery] int quantity)
    {
        if (quantity <= 0)
        {
            return BadRequest("Quantity must be greater than zero.");
        }

        var detail =
            await _orderDetailService.GetOrderDetailDetailsAsync(id);

        if (detail == null)
        {
            return NotFound("Order detail not found!");
        }

        var order =
            await _orderService.GetOrderDetailsAsync(detail.OrderId);

        if (order == null || order.Status != "Pending")
        {
            return Conflict("Only pending orders can be modified!");
        }

        var product =
            await _productService.GetProductDetailsAsync(
                detail.ProductId);

        if (product == null || quantity > product.StockQuantity)
        {
            return BadRequest("Insufficient stock or invalid product!");
        }

        detail.Quantity = quantity;

        await _orderDetailService.ModifyOrderDetail(detail);

        return NoContent();
    }

    // 6. Remove product from order
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var detail =
            await _orderDetailService.GetOrderDetailDetailsAsync(id);

        if (detail == null)
        {
            return NotFound("Order detail not found!");
        }

        var order =
            await _orderService.GetOrderDetailsAsync(detail.OrderId);

        if (order == null || order.Status != "Pending")
        {
            return Conflict("Only pending orders can be modified!");
        }

        int result =
            await _orderDetailService.DeleteOrderDetail(id);

        if (result > 0)
        {
            return NoContent();
        }

        return NotFound("Order detail not found!");
    }
}