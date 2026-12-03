
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class CustomersController : Controller
{
    private readonly CustomerServices _customerService;

    public CustomersController(CustomerServices customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Customer List";

        var customers = await _customerService.GetAllCustomersAsync();

        if (customers.Count > 0)
        {
            return View(customers);
        }

        ViewData["ErrorMessage"] = "Customer Data Not Found";

        return View();
    }
}
