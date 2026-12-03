
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class LoanPaymentsController : Controller
{
    private readonly LoanPaymentServices _loanPaymentService;

    public LoanPaymentsController(
        LoanPaymentServices loanPaymentService)
    {
        _loanPaymentService = loanPaymentService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Loan Payment List";

        var loanPayments =
            await _loanPaymentService.GetAllLoanPaymentsAsync();

        if (loanPayments.Count > 0)
            return View(loanPayments);

        ViewData["ErrorMessage"] = "Loan Payment Data Not Found";
        return View();
    }
}
