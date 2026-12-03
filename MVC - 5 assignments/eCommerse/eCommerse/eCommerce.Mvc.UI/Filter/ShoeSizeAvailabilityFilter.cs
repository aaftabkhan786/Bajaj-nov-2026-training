using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public sealed class ShoeSizeAvailabilityFilter(
    ProductService productService,
    CartItemService cartItemService) : IAsyncActionFilter
{
    private const string CartSessionKey = "CartId";
    private const int AddToCartQuantity = 1;
    private const int AddToCartShoeSize = 7;
    private const string InsufficientStockMessage = "Insufficient stock for the selected shoe size.";

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        Console.WriteLine("--------------------------------------------------------------------------------------------------");
        Console.WriteLine("This is filter");
        Console.WriteLine("--------------------------------------------------------------------------------------------------");
        var actionName = context.ActionDescriptor.RouteValues.TryGetValue("action", out var routeActionName)
            ? routeActionName
            : null;
        var isValid = actionName?.ToUpperInvariant() switch
        {
            "ADDTOCART" => await ValidateAddToCartAsync(context),
            "CHANGEQUANTITY" => await ValidateQuantityChangeAsync(context),
            "CHECKOUT" or "CREATEPAYMENTORDER" => await ValidateCartAsync(context),
            _ => true
        };

        if (isValid)
        {
            await next();
        }
    }

    private async Task<bool> ValidateAddToCartAsync(ActionExecutingContext context)
    {
        if (!TryGetInt(context, "productId", out var productId) || productId <= 0)
        {
            SetError(context, StatusCodes.Status400BadRequest, "A valid shoe must be selected.");
            return false;
        }

        context.ActionArguments["quantity"] = AddToCartQuantity;
        context.ActionArguments["shoeSize"] = AddToCartShoeSize;

        var product = await productService.GetProductDetailsAsync(productId);
        if (product is null)
        {
            SetError(context, StatusCodes.Status404NotFound, "The selected shoe could not be found.");
            return false;
        }

        var existingQuantity = 0L;
        var cartId = context.HttpContext.Session.GetInt32(CartSessionKey);
        if (cartId.HasValue)
        {
            var cartItems = await cartItemService.GetCartItemsByCartId(cartId.Value);
            existingQuantity = cartItems
                .Where(item => item.ProductId == productId && item.Size == AddToCartShoeSize)
                .Sum(item => (long)item.Quantity);
        }

        if (existingQuantity + AddToCartQuantity > product.Quantity)
        {
            SetError(context, StatusCodes.Status409Conflict, InsufficientStockMessage);
            return false;
        }

        return true;
    }

    private async Task<bool> ValidateQuantityChangeAsync(ActionExecutingContext context)
    {
        if (!TryGetInt(context, "cartItemId", out var cartItemId)
            || !TryGetInt(context, "change", out var change)
            || cartItemId <= 0
            || change is not (-1 or 1))
        {
            SetError(context, StatusCodes.Status400BadRequest, "The requested cart quantity change is invalid.");
            return false;
        }

        var cartId = context.HttpContext.Session.GetInt32(CartSessionKey);
        if (!cartId.HasValue)
        {
            return true;
        }

        var cartItems = await cartItemService.GetCartItemsByCartId(cartId.Value);
        var cartItem = cartItems.FirstOrDefault(item => item.CartItemId == cartItemId);
        if (cartItem is null || change < 0)
        {
            return true;
        }

        var product = await productService.GetProductDetailsAsync(cartItem.ProductId);
        if (product is null)
        {
            SetError(context, StatusCodes.Status404NotFound, "The selected shoe could not be found.");
            return false;
        }

        var totalProductQuantity = cartItems
            .Where(item => item.ProductId == cartItem.ProductId)
            .Sum(item => (long)item.Quantity);
        if (totalProductQuantity + change > product.Quantity)
        {
            SetError(context, StatusCodes.Status409Conflict, InsufficientStockMessage);
            return false;
        }

        return true;
    }

    private async Task<bool> ValidateCartAsync(ActionExecutingContext context)
    {
        var cartId = context.HttpContext.Session.GetInt32(CartSessionKey);
        if (!cartId.HasValue)
        {
            return true;
        }

        var cartItems = (await cartItemService.GetCartItemsByCartId(cartId.Value)).ToList();
        if (cartItems.Count == 0)
        {
            return true;
        }

        if (cartItems.Any(item => item.Quantity <= 0 || item.Size <= 0))
        {
            SetError(context, StatusCodes.Status400BadRequest, "The cart contains an invalid shoe size or quantity.");
            return false;
        }

        var products = new Dictionary<int, Product>();
        foreach (var productId in cartItems.Select(item => item.ProductId).Distinct())
        {
            var product = await productService.GetProductDetailsAsync(productId);
            if (product is null)
            {
                SetError(context, StatusCodes.Status404NotFound, "A shoe in the cart could not be found.");
                return false;
            }

            products.Add(productId, product);
        }

        foreach (var group in cartItems.GroupBy(item => item.ProductId))
        {
            if (group.Sum(item => (long)item.Quantity) > products[group.Key].Quantity)
            {
                SetError(context, StatusCodes.Status409Conflict, InsufficientStockMessage);
                return false;
            }
        }

        return true;
    }

    private static bool TryGetInt(ActionExecutingContext context, string argumentName, out int value)
    {
        if (context.ActionArguments.TryGetValue(argumentName, out var argument) && argument is int intValue)
        {
            value = intValue;
            return true;
        }

        value = default;
        return false;
    }

    private static void SetError(ActionExecutingContext context, int statusCode, string message)
    {
        context.Result = new ObjectResult(new { message })
        {
            StatusCode = statusCode
        };
    }
}
