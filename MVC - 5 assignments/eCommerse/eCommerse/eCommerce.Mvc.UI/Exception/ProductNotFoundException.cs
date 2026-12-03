namespace eCommerce.Mvc.UI.Exception;

public class ProductNotFoundException : System.Exception
{
    public ProductNotFoundException(string message)
        : base(message)
    {
    }
}
