
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class AccountsController : Controller
{
    private readonly AccountServices _accountService;

    public AccountsController(AccountServices accountService)
    {
        _accountService = accountService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Account List";

        var accounts = await _accountService.GetAllAccountsAsync();

        if (accounts.Count > 0)
            return View(accounts);

        ViewData["ErrorMessage"] = "Account Data Not Found";
        return View();
    }
}
