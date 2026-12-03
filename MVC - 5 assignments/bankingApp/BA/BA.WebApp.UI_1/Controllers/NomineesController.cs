
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class NomineesController : Controller
{
    private readonly NomineeServices _nomineeService;

    public NomineesController(NomineeServices nomineeService)
    {
        _nomineeService = nomineeService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Nominee List";

        var nominees = await _nomineeService.GetAllNomineesAsync();

        if (nominees.Count > 0)
            return View(nominees);

        ViewData["ErrorMessage"] = "Nominee Data Not Found";
        return View();
    }
}
