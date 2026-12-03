
using BA.Application.Service;
using Microsoft.AspNetCore.Mvc;

namespace BA.WebApp.UI_1.Controllers;

public class CardsController : Controller
{
    private readonly CardServices _cardService;

    public CardsController(CardServices cardService)
    {
        _cardService = cardService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Card List";

        var cards = await _cardService.GetAllCardsAsync();

        if (cards.Count > 0)
            return View(cards);

        ViewData["ErrorMessage"] = "Card Data Not Found";
        return View();
    }
}
