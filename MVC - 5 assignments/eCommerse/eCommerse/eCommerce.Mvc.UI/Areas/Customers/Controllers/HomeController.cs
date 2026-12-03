using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.MVC.UI.Areas.Customers.Controllers;

[Area("Customers")]
public class HomeController : Controller
{

    // GET
    [Authorize(Roles = "Admin")]
    public IActionResult Index()
    {
        return View();
    }
}