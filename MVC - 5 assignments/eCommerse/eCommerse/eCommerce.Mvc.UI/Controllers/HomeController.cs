using eCommerce.Application.Services;
using eCommerce.Domain.ViewModels;
using eCommerce.Mvc.UI.Filter;
using Microsoft.AspNetCore.Mvc;
// using eCommerce.Service;  // <- your service-layer namespace

namespace eCommerce.Mvc.UI.Controllers;
[BajajController]
public class HomeController : Controller
{
    private readonly ProductService _productService;
    private readonly CategoryService _categoryService;

    public HomeController(ProductService productService, CategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }
    [BajajActionMethod]
    public async Task<IActionResult> Index()
    {
        HttpContext.Session.SetString("SessionId", "true");

        ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
        var products = await _productService.GetAllProductsAsync();

        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> GetFilteredProducts(
    [FromQuery] ProductFilterModel filter)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _productService
            .GetFilteredProductsAsync(filter);

        return Json(new
        {
            Items = result.Items.Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.UnitPrice,
                p.Discount,
                p.Picture,
                p.CategoryId,
                p.Gender,
                p.ShoeType,
                p.Quantity,

                CategoryName = p.Category?.CategoryName
            }),

            result.TotalRecords,
            result.PageNumber,
            result.PageSize,
            result.TotalPages,
            result.HasPreviousPage,
            result.HasNextPage
        });
    }








    public IActionResult Privacy() => View();

    //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    //public IActionResult Error()
    //{
    //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    //}
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }
}