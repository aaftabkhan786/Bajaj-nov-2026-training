
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class BeneficiariesController : Controller
{
    private readonly BeneficiaryServices _beneficiaryService;

    public BeneficiariesController(
        BeneficiaryServices beneficiaryService)
    {
        _beneficiaryService = beneficiaryService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Beneficiary List";

        var beneficiaries =
            await _beneficiaryService.GetAllBeneficiariesAsync();

        if (beneficiaries.Count > 0)
            return View(beneficiaries);

        ViewData["ErrorMessage"] = "Beneficiary Data Not Found";
        return View();
    }
}
