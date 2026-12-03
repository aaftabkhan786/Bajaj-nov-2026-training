using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public class BajajGlobalFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        //Console.WriteLine("I am global filter - OnActionExecuting");
    }
    public void OnActionExecuted(ActionExecutedContext context)
    {
        //Console.WriteLine("I am global filter - OnActionExecuted");
    }
}
