using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Mvc.UI.Exception;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.MVC.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private const string ProductsCacheKey = "AllProducts";
    private readonly IMemoryCache _cache;
    private readonly ProductService _productService;

    public HomeController(ProductService productService, IMemoryCache cache)
    {
        _productService = productService;
        _cache = cache;
    }
    

    // GET
    public async Task<IActionResult> Index()
    {
        var products = await _cache.GetOrCreateAsync(ProductsCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _productService.GetAllProductsAsync();
        });

        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductDetailsAsync(id);
        return View(product);
    }

    public async Task<IActionResult> CatWiseProducts(int id)
    {
        var products = (await _productService.GetAllProductsAsync()).Where(p => p.CategoryId == id);
        return View("Index",products.ToList());
    }

    
}