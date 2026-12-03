
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class LoansController : Controller
{
    private readonly LoanServices _loanService;

    public LoansController(LoanServices loanService)
    {
        _loanService = loanService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Loan List";

        var loans = await _loanService.GetAllLoansAsync();

        if (loans.Count > 0)
            return View(loans);

        ViewData["ErrorMessage"] = "Loan Data Not Found";
        return View();
    }
}
