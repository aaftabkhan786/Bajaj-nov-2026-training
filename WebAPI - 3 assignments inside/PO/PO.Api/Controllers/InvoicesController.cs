using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PO.Application.Services;
using PO.Models;
using PO.Dal;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoicesController(
    InvoiceService _invoiceService,
    OrderService _orderService,
    PaymentService _paymentService,
    OrderDetailService _orderDetailService,
    PoDbContext _dbContext)
    : ControllerBase
{
    // 1. Get all invoices
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public async Task<ActionResult<List<Invoice>>> Get()
    {
        var invoices =
            await _invoiceService.GetAllInvoiceAsync();

        if (invoices.Count > 0)
        {
            return Ok(invoices);
        }

        return NoContent();
    }

    // 2. Get invoice by ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Invoice>> Get(int id)
    {
        var invoice =
            await _invoiceService.GetInvoiceDetailsAsync(id);

        if (invoice != null)
        {
            return Ok(invoice);
        }

        return NotFound("Invoice not found!");
    }

    // 3. Pagination and sorting
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<Invoice>>> GetPaged(
        [FromQuery] PaginationParams parameters)
    {
        try
        {
            var invoices =
                await _invoiceService.GetPagedInvoiceAsync(parameters);

            return Ok(invoices);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }

    // 4. Get invoice by Order ID
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("order/{orderId:int}")]
    public async Task<ActionResult<Invoice>> GetByOrderId(int orderId)
    {
        var invoices =
            await _invoiceService.GetAllInvoiceAsync();

        var invoice =
            invoices.FirstOrDefault(i => i.OrderId == orderId);

        if (invoice == null)
        {
            return NotFound("Invoice not found for this order!");
        }

        return Ok(invoice);
    }

    // 5. Generate invoice
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<ActionResult<Invoice>> Post(
        [FromQuery] int orderId)
    {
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

        // Validate order status
        string[] allowedStatuses =
        {
            "Paid", "Shipped", "Delivered"
        };

        if (!allowedStatuses.Contains(order.Status))
        {
            return Conflict(
                "Invoice can only be generated after payment!");
        }

        // Check existing invoice
        var invoices =
            await _invoiceService.GetAllInvoiceAsync();

        if (invoices.Any(i => i.OrderId == orderId))
        {
            return Conflict(
                "Invoice already generated for this order!");
        }

        // Validate payment
        var payments =
            await _paymentService.GetAllPaymentAsync();

        var payment =
            payments.FirstOrDefault(p => p.OrderId == orderId);

        if (payment == null)
        {
            return Conflict("Payment not completed!");
        }

        // Retrieve order details
        var allDetails =
            await _orderDetailService.GetAllOrderDetailAsync();

        var orderDetails = allDetails
            .Where(d => d.OrderId == orderId)
            .ToList();

        if (orderDetails.Count == 0)
        {
            return BadRequest("Order does not contain any products!");
        }

        // Calculate total invoice amount
        decimal totalAmount = orderDetails.Sum(
            d => d.Quantity * d.UnitPrice);

        // Verify payment amount
        if (payment.Amount != totalAmount)
        {
            return Conflict(new
            {
                Message = "Payment amount mismatch!",
                OrderAmount = totalAmount,
                PaymentAmount = payment.Amount
            });
        }

        // Create invoice entity
        var invoice = new Invoice
        {
            OrderId = orderId,
            InvoiceDate = DateTime.Now,
            TotalAmount = totalAmount
        };

        int result =
            await _invoiceService.RegisterInvoice(invoice);

        if (result <= 0)
        {
            return BadRequest("Invoice generation failed!");
        }

        await transaction.CommitAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = invoice.Id },
            new
            {
                invoice.Id,
                invoice.OrderId,
                invoice.InvoiceDate,
                invoice.TotalAmount
            });
    }
}