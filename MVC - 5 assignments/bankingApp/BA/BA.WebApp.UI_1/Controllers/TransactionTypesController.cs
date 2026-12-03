
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class TransactionTypesController : Controller
{
    private readonly TransactionTypeServices _transactionTypeService;

    public TransactionTypesController(
        TransactionTypeServices transactionTypeService)
    {
        _transactionTypeService = transactionTypeService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Transaction Type List";

        var transactionTypes =
            await _transactionTypeService.GetAllTransactionTypesAsync();

        if (transactionTypes.Count > 0)
            return View(transactionTypes);

        ViewData["ErrorMessage"] = "Transaction Type Data Not Found";
        return View();
    }
}
