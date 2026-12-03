using System.Diagnostics;

namespace eCommerce.Mvc.UI.CustomMiddleware;

public sealed class InventoryLoggingMiddleware(
    RequestDelegate next,
    ILogger<InventoryLoggingMiddleware> logger)
{

    private static readonly HashSet<string> InventoryActions = new(StringComparer.OrdinalIgnoreCase)
    {
        "AddToCart",
        "ChangeQuantity",
        "Checkout",
        "CreatePaymentOrder",
        "VerifyPayment",
        "PlaceOrder",
        "UpdateStock",
        "CheckSizeAvailability",
        "CheckShoeSizeAvailability",
        "CheckAvailability",
        "IsSizeAvailable"
    };

    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsInventoryRequest(context.Request.Path))
        {
            await next(context);
            return;
        }

        var timestamp = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await next(context);
        }
        catch (System.Exception exception)
        {
            stopwatch.Stop();
            var statusCode = context.Response.StatusCode >= StatusCodes.Status500InternalServerError
                ? context.Response.StatusCode
                : StatusCodes.Status500InternalServerError;

            logger.LogError(
                exception,
                "Inventory request {Method} {Path} at {Timestamp} failed with status {StatusCode} after {DurationMs}ms. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                timestamp,
                statusCode,
                stopwatch.ElapsedMilliseconds,
                context.TraceIdentifier);

            throw;
        }

        stopwatch.Stop();
        var responseStatusCode = context.Response.StatusCode;
        var logLevel = responseStatusCode >= StatusCodes.Status500InternalServerError
            ? LogLevel.Error
            : responseStatusCode >= StatusCodes.Status400BadRequest
                ? LogLevel.Warning
                : LogLevel.Information;

        logger.Log(
            logLevel,
            "Inventory request {Method} {Path} at {Timestamp} completed with status {StatusCode} in {DurationMs}ms. TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            timestamp,
            responseStatusCode,
            stopwatch.ElapsedMilliseconds,
            context.TraceIdentifier);
        Console.WriteLine("--------------------------------------------------------------------------------------------------");
        Console.WriteLine("This is MiddleWare");
        Console.WriteLine("--------------------------------------------------------------------------------------------------");
    }

    private static bool IsInventoryRequest(PathString path)
    {
        var segments = path.Value?
            .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return segments is { Length: > 0 } && InventoryActions.Contains(segments[^1]);
    }
}
