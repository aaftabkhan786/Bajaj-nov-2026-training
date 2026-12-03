
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class BranchesController : Controller
{
    private readonly BranchServices _branchService;

    public BranchesController(BranchServices branchService)
    {
        _branchService = branchService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Branch List";

        var branches = await _branchService.GetAllBranchesAsync();

        if (branches.Count > 0)
            return View(branches);

        ViewData["ErrorMessage"] = "Branch Data Not Found";
        return View();
    }
}
