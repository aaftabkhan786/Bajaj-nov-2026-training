
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class AccountTypesController : Controller
{
    private readonly AccountTypeServices _accountTypeService;

    public AccountTypesController(AccountTypeServices accountTypeService)
    {
        _accountTypeService = accountTypeService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Account Type List";

        var accountTypes =
            await _accountTypeService.GetAllAccountTypesAsync();

        if (accountTypes.Count > 0)
            return View(accountTypes);

        ViewData["ErrorMessage"] = "Account Type Data Not Found";
        return View();
    }
}
