
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class TransactionsController : Controller
{
    private readonly TransactionServices _transactionService;

    public TransactionsController(TransactionServices transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Transaction List";

        var transactions =
            await _transactionService.GetAllTransactionsAsync();

        if (transactions.Count > 0)
            return View(transactions);

        ViewData["ErrorMessage"] = "Transaction Data Not Found";
        return View();
    }
}
