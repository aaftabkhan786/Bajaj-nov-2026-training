namespace eCommerce.Mvc.UI.CustomMiddleware;

public class LoggingMiddleware(RequestDelegate next)
{
    //public async Task InvokeAsync(HttpContext context)
    //{
    //    Console.WriteLine($"Before class middleware : {context.Request.Path}");
    //    await next(context);
    //    Console.WriteLine($"After class middleware : {context.Response.StatusCode}");
    //}
}
