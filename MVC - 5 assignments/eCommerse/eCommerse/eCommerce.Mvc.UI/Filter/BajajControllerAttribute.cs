using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public class BajajControllerAttribute : Attribute, IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        //Console.WriteLine("Controller level filter - OnActionExecuting");
    }
    public void OnActionExecuted(ActionExecutedContext context)
    {
        //Console.WriteLine("Controller level filter - OnActionExecuted");
    }
}
