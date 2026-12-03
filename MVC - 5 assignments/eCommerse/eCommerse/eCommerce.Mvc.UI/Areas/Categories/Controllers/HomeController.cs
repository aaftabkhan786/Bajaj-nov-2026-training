
using eCommerce.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.MVC.UI.Areas.Categories.Controllers;

[Area("Categories")]

public class HomeController : Controller
{
    
    private readonly CategoryService _categoryService;
    private readonly IMemoryCache _memoryCache;


    public HomeController(CategoryService categoryService, IMemoryCache memoryCache)
    {
        _categoryService = categoryService;
        _memoryCache = memoryCache;
    }

    // GET
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Bajaj Categories List";
        IEnumerable<Domain.Category> categories = _memoryCache.Get("CategoriesCache") as IEnumerable<Domain.Category>;

        if (categories == null)
        {
            var cats = await _categoryService.GetAllCategoriesAsync();
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration = new TimeSpan(0, 5, 0)

            };
            
            _memoryCache.Set("CategoriesCache", cats, options);
            categories = cats;

        }
       
        return View(categories);
    }
}