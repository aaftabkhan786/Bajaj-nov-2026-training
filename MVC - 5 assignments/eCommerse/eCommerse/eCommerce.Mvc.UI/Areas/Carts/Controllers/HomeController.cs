using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using eCommerce.Application;
using eCommerce.Application.Services;
using eCommerce.Dal;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using eCommerce.Mvc.UI.Services;
using eCommerce.Mvc.UI.Filter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers;

[Area("Carts")]
public class HomeController(
    CartService cartsService,
    CartItemService cartItemsService,
    CommonQueriesService commonQueriesService,
    ProductService productService,
    ECommerceDbContext dbContext,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<HomeController> logger) : Controller
{
    private const string CartSessionKey = "CartId";
    private const string PaymentOrderSessionKey = "PaymentOrderId";

    public async Task<IActionResult> YourCart()
    {
        var cartId = HttpContext.Session.GetInt32(CartSessionKey);
        if (cartId is null)
        {
            return View(new List<YourCartVm>());
        }

        var items = await commonQueriesService.GetAllCartItemsAsync(cartId.Value);
        if (items.Count == 0)
        {
            await DeleteEmptyCartAsync(cartId.Value);
        }

        return View(items);
    }

    [ServiceFilter(typeof(ShoeSizeAvailabilityFilter))]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, int shoeSize = 7)
    {
        if (quantity < 1)
        {
            return BadRequest();
        }

        var product = await productService.GetProductDetailsAsync(productId);
        if (product is null || product.Quantity < 1)
        {
            TempData["CartMessage"] = "This product is currently unavailable.";
            return RedirectToAction("Index", "Home", new { area = "Products" });
        }

        var cartId = HttpContext.Session.GetInt32(CartSessionKey);
        var createdCart = false;
        if (cartId is null)
        {
            var cart = new Cart { CartDate = DateTime.Now, CustomerId = 1 };
            await cartsService.CreateCartAsync(cart);
            cartId = cart.CartId;
            HttpContext.Session.SetInt32(CartSessionKey, cartId.Value);
            createdCart = true;
        }

        var existingItem = (await cartItemsService.GetCartItemsByCartId(cartId.Value))
            .FirstOrDefault(item => item.ProductId == productId && item.Size == shoeSize);

        var result = 0;
        if (existingItem is not null)
        {
            var newQuantity = Math.Min(existingItem.Quantity + quantity, product.Quantity);
            if (newQuantity > existingItem.Quantity)
            {
                existingItem.Quantity = newQuantity;
                result = await cartItemsService.UpdateCartItem(existingItem);
            }
        }
        else if (quantity <= product.Quantity)
        {
            result = await cartItemsService.AddNewCartItem(new CartItem
            {
                CartId = cartId.Value,
                ProductId = productId,
                Quantity = quantity,
                Size = shoeSize
            });
        }

        if (result > 0)
        {
            return RedirectToAction(nameof(YourCart));
        }

        if (createdCart)
        {
            await DeleteEmptyCartAsync(cartId.Value);
        }

        TempData["CartMessage"] = "The requested quantity is not available.";
        return RedirectToAction(nameof(YourCart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ServiceFilter(typeof(ShoeSizeAvailabilityFilter))]
    public async Task<IActionResult> ChangeQuantity(int cartItemId, int change)
    {
        if (change is not (-1 or 1))
        {
            return BadRequest();
        }

        var cartId = HttpContext.Session.GetInt32(CartSessionKey);
        if (cartId is null)
        {
            return RedirectToAction(nameof(YourCart));
        }

        var cartItem = (await cartItemsService.GetCartItemsByCartId(cartId.Value))
            .FirstOrDefault(item => item.CartItemId == cartItemId);
        if (cartItem is null)
        {
            return NotFound();
        }

        if (change > 0)
        {
            var product = await productService.GetProductDetailsAsync(cartItem.ProductId);
            if (product is null || cartItem.Quantity >= product.Quantity)
            {
                TempData["CartMessage"] = "The maximum available quantity is already in your cart.";
                return RedirectToAction(nameof(YourCart));
            }
        }

        cartItem.Quantity = Math.Max(1, cartItem.Quantity + change);
        var updateResult = await cartItemsService.UpdateCartItem(cartItem);
        if (updateResult <= 0)
        {
            TempData["CartMessage"] = "Your quantity could not be updated. Please try again.";
        }

        return RedirectToAction(nameof(YourCart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        var cartId = HttpContext.Session.GetInt32(CartSessionKey);
        if (cartId is null)
        {
            return RedirectToAction(nameof(YourCart));
        }

        var cartItem = (await cartItemsService.GetCartItemsByCartId(cartId.Value))
            .FirstOrDefault(item => item.CartItemId == cartItemId);
        if (cartItem is null)
        {
            return NotFound();
        }

        var result = await cartItemsService.RemoveCartItem(cartItemId);
        if (result > 0)
        {
            await DeleteEmptyCartAsync(cartId.Value);
        }
        else
        {
            TempData["CartMessage"] = "This item could not be removed. Please try again.";
        }

        return RedirectToAction(nameof(YourCart));
    }

    [ServiceFilter(typeof(ShoeSizeAvailabilityFilter))]
    public async Task<IActionResult> Checkout()
    {
        var cartId = HttpContext.Session.GetInt32(CartSessionKey);
        if (cartId is null)
        {
            return RedirectToAction(nameof(YourCart));
        }

        var items = await commonQueriesService.GetAllCartItemsAsync(cartId.Value);
        if (items.Count == 0)
        {
            await DeleteEmptyCartAsync(cartId.Value);
            return RedirectToAction(nameof(YourCart));
        }

        var keyId = configuration["Razorpay:KeyId"];
        ViewBag.RazorpayEnabled = IsTestConfiguration(keyId, configuration["Razorpay:KeySecret"]);
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ServiceFilter(typeof(ShoeSizeAvailabilityFilter))]
    public async Task<IActionResult> CreatePaymentOrder()
    {
        var keyId = configuration["Razorpay:KeyId"];
        var keySecret = configuration["Razorpay:KeySecret"];
        if (!IsTestConfiguration(keyId, keySecret))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Razorpay test keys are not configured. No payment was started." });
        }

        var cartId = HttpContext.Session.GetInt32(CartSessionKey);
        if (cartId is null)
        {
            return BadRequest(new { message = "Your cart is empty. Please add items before paying." });
        }

        var cart = await dbContext.Carts.Include(item => item.Customer)
            .SingleOrDefaultAsync(item => item.CartId == cartId.Value);
        var cartItems = await dbContext.CartItems.Include(item => item.Product)
            .Where(item => item.CartId == cartId.Value).ToListAsync();
        if (cart is null || cartItems.Count == 0)
        {
            return BadRequest(new { message = "Your cart is empty. Please add items before paying." });
        }

        if (cartItems.Any(item => item.Quantity < 1 || item.Product.Quantity < item.Quantity))
        {
            return Conflict(new { message = "One or more items no longer have enough stock. Please review your cart." });
        }

        var amount = cartItems.Sum(item => CalculateLineTotal(item.Product.UnitPrice, item.Product.Discount, item.Quantity));
        var amountInPaise = decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);
        if (amountInPaise is <= 0 or > int.MaxValue)
        {
            return BadRequest(new { message = "The order total is outside the supported payment range." });
        }

        var client = httpClientFactory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders")
        {
            Content = JsonContent.Create(new
            {
                amount = (long)amountInPaise,
                currency = "INR",
                receipt = $"c{cartId.Value}-{Guid.NewGuid():N}"
            })
        };
        request.Headers.Authorization = CreateBasicAuthorization(keyId!, keySecret!);

        string providerOrderId;
        try
        {
            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Razorpay order creation failed with status {StatusCode}.", response.StatusCode);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "The payment provider could not start checkout. Please try again." });
            }

            using var responseBody = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            providerOrderId = responseBody.RootElement.GetProperty("id").GetString()
                ?? throw new JsonException("Razorpay returned an empty order id.");
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Unable to connect to Razorpay while creating an order.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Could not reach the payment provider. Please try again." });
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "Razorpay returned an invalid order response.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "The payment provider returned an invalid response." });
        }

        var order = new PaymentOrder
        {
            CartId = cart.CartId,
            ProviderOrderId = providerOrderId,
            Amount = amount,
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow,
            CustomerName = cart.Customer.ContactName,
            CustomerEmail = cart.Customer.Email,
            CustomerAddress = $"{cart.Customer.Address}, {cart.Customer.City}, {cart.Customer.Zipcode}",
            Items = cartItems.Select(item =>
            {
                var unitPrice = decimal.Round(Convert.ToDecimal(item.Product.UnitPrice, CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);
                var discount = Math.Clamp(item.Product.Discount, 0, 70);
                return new PaymentOrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.ProductName,
                    Quantity = item.Quantity,
                    Size = item.Size,
                    UnitPrice = unitPrice,
                    Discount = discount,
                    LineTotal = CalculateLineTotal(item.Product.UnitPrice, discount, item.Quantity)
                };
            }).ToList()
        };

        dbContext.PaymentOrders.Add(order);
        await dbContext.SaveChangesAsync();
        HttpContext.Session.SetInt32(PaymentOrderSessionKey, order.PaymentOrderId);

        return Ok(new
        {
            keyId,
            orderId = providerOrderId,
            amount = (long)amountInPaise,
            currency = "INR",
            name = order.CustomerName,
            email = order.CustomerEmail,
            description = "Learning store order"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPayment([FromBody] RazorpayPaymentCallback callback)
    {
        if (string.IsNullOrWhiteSpace(callback.RazorpayOrderId)
            || string.IsNullOrWhiteSpace(callback.RazorpayPaymentId)
            || callback.RazorpayPaymentId.Length > 100
            || string.IsNullOrWhiteSpace(callback.RazorpaySignature)
            || callback.RazorpaySignature.Length != 64)
        {
            return BadRequest(new { message = "The payment response is incomplete." });
        }

        var paymentOrderId = HttpContext.Session.GetInt32(PaymentOrderSessionKey);
        if (paymentOrderId is null)
        {
            return NotFound(new { message = "No checkout session was found for this payment." });
        }

        var order = await dbContext.PaymentOrders.Include(item => item.Items)
            .SingleOrDefaultAsync(item => item.PaymentOrderId == paymentOrderId.Value);
        if (order is null || !string.Equals(order.ProviderOrderId, callback.RazorpayOrderId, StringComparison.Ordinal))
        {
            return NotFound(new { message = "The payment order could not be found." });
        }

        if (order.Status == "Paid")
        {
            return Ok(new { successUrl = Url.Action(nameof(PaymentComplete)), message = "Payment verified." });
        }

        var keyId = configuration["Razorpay:KeyId"];
        var keySecret = configuration["Razorpay:KeySecret"];
        if (!IsTestConfiguration(keyId, keySecret))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Razorpay test keys are not configured." });
        }

        var expectedSignature = Convert.ToHexString(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(keySecret!),
            Encoding.UTF8.GetBytes($"{callback.RazorpayOrderId}|{callback.RazorpayPaymentId}")));
        byte[] expectedBytes;
        byte[] suppliedBytes;
        try
        {
            expectedBytes = Convert.FromHexString(expectedSignature);
            suppliedBytes = Convert.FromHexString(callback.RazorpaySignature);
        }
        catch (FormatException)
        {
            return BadRequest(new { message = "The payment signature is invalid." });
        }

        if (expectedBytes.Length != suppliedBytes.Length || !CryptographicOperations.FixedTimeEquals(expectedBytes, suppliedBytes))
        {
            return BadRequest(new { message = "The payment signature could not be verified." });
        }

        var client = httpClientFactory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"https://api.razorpay.com/v1/payments/{Uri.EscapeDataString(callback.RazorpayPaymentId)}");
        request.Headers.Authorization = CreateBasicAuthorization(keyId!, keySecret!);

        try
        {
            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Razorpay payment lookup failed with status {StatusCode}.", response.StatusCode);
                return StatusCode(StatusCodes.Status502BadGateway,
                    new { message = "Could not confirm payment with the provider. Please try again." });
            }

            using var responseBody = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var payment = responseBody.RootElement;
            var isCaptured = payment.TryGetProperty("status", out var status)
                && status.ValueKind == JsonValueKind.String
                && status.GetString() == "captured";
            var matchesOrder = payment.TryGetProperty("order_id", out var providerOrder)
                && providerOrder.ValueKind == JsonValueKind.String
                && providerOrder.GetString() == order.ProviderOrderId;
            var matchesAmount = payment.TryGetProperty("amount", out var providerAmount)
                && providerAmount.TryGetInt64(out var paidAmount)
                && paidAmount == decimal.ToInt64(decimal.Round(order.Amount * 100m, 0, MidpointRounding.AwayFromZero));
            var matchesCurrency = payment.TryGetProperty("currency", out var currency)
                && currency.ValueKind == JsonValueKind.String
                && currency.GetString() == "INR";
            if (!isCaptured || !matchesOrder || !matchesAmount || !matchesCurrency)
            {
                return BadRequest(new { message = "The payment has not been captured for this order." });
            }
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "Unable to confirm a Razorpay payment.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "Could not reach the payment provider to confirm payment." });
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "Razorpay returned an invalid payment response.");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { message = "The payment provider returned an invalid response." });
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        order.ProviderPaymentId = callback.RazorpayPaymentId;
        order.Status = "Paid";
        order.PaidAtUtc = DateTime.UtcNow;

        var cart = await dbContext.Carts.FindAsync(order.CartId);
        var cartItems = cart is null
            ? []
            : await dbContext.CartItems.Include(item => item.Product)
                .Where(item => item.CartId == order.CartId).ToListAsync();
        var cartMatchesOrder = cartItems.Count == order.Items.Count
            && order.Items.All(purchased => cartItems.Any(current =>
                current.ProductId == purchased.ProductId
                && current.Quantity == purchased.Quantity
                && current.Size == purchased.Size));
        if (cart is not null && cartMatchesOrder)
        {
            dbContext.Carts.Remove(cart);
        }

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
        HttpContext.Session.SetInt32(PaymentOrderSessionKey, order.PaymentOrderId);
        if (cart is not null && cartMatchesOrder
            && HttpContext.Session.GetInt32(CartSessionKey) == order.CartId)
        {
            HttpContext.Session.Remove(CartSessionKey);
        }

        return Ok(new
        {
            successUrl = Url.Action(nameof(PaymentComplete)),
            message = cartMatchesOrder ? "Payment verified." : "Payment verified. Your updated cart was kept."
        });
    }

    public async Task<IActionResult> PaymentComplete()
    {
        var paymentOrderId = HttpContext.Session.GetInt32(PaymentOrderSessionKey);
        if (paymentOrderId is null)
        {
            return NotFound();
        }

        var order = await dbContext.PaymentOrders.Include(item => item.Items)
            .SingleOrDefaultAsync(item => item.PaymentOrderId == paymentOrderId.Value && item.Status == "Paid");
        return order is null ? NotFound() : View(order);
    }

    public async Task<IActionResult> DownloadInvoice()
    {
        var paymentOrderId = HttpContext.Session.GetInt32(PaymentOrderSessionKey);
        if (paymentOrderId is null)
        {
            return NotFound();
        }

        var order = await dbContext.PaymentOrders.Include(item => item.Items)
            .SingleOrDefaultAsync(item => item.PaymentOrderId == paymentOrderId.Value && item.Status == "Paid");
        if (order is null)
        {
            return NotFound();
        }

        return File(InvoicePdfGenerator.Create(order), "application/pdf", $"invoice-{order.PaymentOrderId}.pdf");
    }

    private static bool IsTestConfiguration(string? keyId, string? keySecret) =>
        !string.IsNullOrWhiteSpace(keyId)
        && keyId.StartsWith("rzp_test_", StringComparison.Ordinal)
        && !string.IsNullOrWhiteSpace(keySecret);

    private static AuthenticationHeaderValue CreateBasicAuthorization(string keyId, string keySecret) =>
        new("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}")));

    private static decimal CalculateLineTotal(double unitPrice, int discount, int quantity)
    {
        var price = decimal.Round(Convert.ToDecimal(unitPrice, CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);
        return decimal.Round(price * (100 - Math.Clamp(discount, 0, 70)) / 100m * quantity, 2, MidpointRounding.AwayFromZero);
    }

    private async Task DeleteEmptyCartAsync(int cartId)
    {
        if (!(await cartItemsService.GetCartItemsByCartId(cartId)).Any())
        {
            await cartsService.DeleteCartAsync(cartId);
            HttpContext.Session.Remove(CartSessionKey);
        }
    }

    public sealed class RazorpayPaymentCallback
    {
        [JsonPropertyName("razorpay_order_id")]
        public string RazorpayOrderId { get; set; } = string.Empty;

        [JsonPropertyName("razorpay_payment_id")]
        public string RazorpayPaymentId { get; set; } = string.Empty;

        [JsonPropertyName("razorpay_signature")]
        public string RazorpaySignature { get; set; } = string.Empty;
    }
}
