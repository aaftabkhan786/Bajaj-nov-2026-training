
namespace eCommerce.Mvc.UI.Exception;

public class OutOfStockException : System.Exception
{
    public OutOfStockException(string message)
        : base(message)
    {

    }
}
