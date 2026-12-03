using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filter;

public class BajajActionMethodAttribute: Attribute, IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        //Console.WriteLine("BajajAction method level filter - OnActionExecuting");
    }
    public void OnActionExecuted(ActionExecutedContext context)
    {
        //Console.WriteLine("BajajAction method level filter - OnActionExecuted");
    }
}
