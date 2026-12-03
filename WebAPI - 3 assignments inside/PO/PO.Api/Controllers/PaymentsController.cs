using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PO.Application.Services;
using PO.Models;
using PO.Dal;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController(
    PaymentService _paymentService,
    OrderService _orderService,
    OrderDetailService _orderDetailService,
    PoDbContext _dbContext)
    : ControllerBase
{
    // 1. Get all payments
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Payment>>> Get()
    {
        var payments =
            await _paymentService.GetAllPaymentAsync();

        if (payments.Count > 0)
        {
            return Ok(payments);
        }

        return NoContent();
    }

    // 2. Get payment by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Payment>> Get(int id)
    {
        var payment =
            await _paymentService.GetPaymentDetailsAsync(id);

        if (payment != null)
        {
            return Ok(payment);
        }

        return NotFound("Payment not found!");
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Payment>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var payments =
                await _paymentService.GetPagedPaymentAsync(parameters);

            return Ok(payments);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Get payment by Order ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<Payment>> GetByOrderId(int orderId)
    {
        var payments =
            await _paymentService.GetAllPaymentAsync();

        var payment =
            payments.FirstOrDefault(p => p.OrderId == orderId);

        if (payment == null)
        {
            return NotFound("Payment not found for this order!");
        }

        return Ok(payment);
    }

    // 5. Record payment
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<ActionResult<Payment>> Post(
        [FromQuery] int orderId,
        [FromQuery] decimal amount,
        [FromQuery] string paymentMethod)
    {
        if (amount <= 0)
        {
            return BadRequest("Invalid payment amount!");
        }

        string[] allowedMethods =
        {
            "Cash", "UPI", "Card", "NetBanking"
        };

        if (!allowedMethods.Contains(
            paymentMethod, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest("Invalid payment method!");
        }

        // Begin database transaction
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        // Validate order
        var order =
            await _orderService.GetOrderDetailsAsync(orderId);

        if (order == null)
        {
            return NotFound("Order not found!");
        }

        // Check existing payment
        var payments =
            await _paymentService.GetAllPaymentAsync();

        if (payments.Any(p => p.OrderId == orderId))
        {
            return Conflict("Payment already completed!");
        }

        // Validate order status
        if (order.Status != "Confirmed")
        {
            return Conflict("Only confirmed orders can be paid!");
        }

        // Get order details
        var allDetails =
            await _orderDetailService.GetAllOrderDetailAsync();

        var orderDetails = allDetails
            .Where(d => d.OrderId == orderId)
            .ToList();

        if (orderDetails.Count == 0)
        {
            return BadRequest("Order does not contain any products!");
        }

        // Calculate total payable amount
        decimal totalAmount = orderDetails.Sum(
            d => d.Quantity * d.UnitPrice);

        if (amount != totalAmount)
        {
            return BadRequest(new
            {
                Message = "Payment amount does not match order total!",
                ExpectedAmount = totalAmount,
                ReceivedAmount = amount
            });
        }

        // Create payment entity
        var payment = new Payment
        {
            OrderId = orderId,
            Amount = amount,
            PaymentMethod = paymentMethod,
            PaymentDate = DateTime.Now
        };

        int result =
            await _paymentService.RegisterPayment(payment);

        if (result <= 0)
        {
            return BadRequest("Payment registration failed!");
        }

        // Update order status
        order.Status = "Paid";

        int updated =
            await _orderService.ModifyOrder(order);

        if (updated <= 0)
        {
            return Conflict("Order status update failed!");
        }

        // Commit both operations
        await transaction.CommitAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = payment.Id },
            new
            {
                payment.Id,
                payment.OrderId,
                payment.Amount,
                payment.PaymentMethod,
                payment.PaymentDate,
                OrderStatus = order.Status
            });
    }
}