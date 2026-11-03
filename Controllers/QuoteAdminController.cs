using Microsoft.AspNetCore.Mvc;

namespace QuoteGeneratorAPI.Controllers;

public class QuoteAdminController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

}