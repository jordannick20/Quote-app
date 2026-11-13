using Microsoft.AspNetCore.Mvc;
using QuoteGeneratorAPI.Models;

namespace QuoteGeneratorAPI.Controllers;

public class QuoteAdminController : Controller
{

    public IActionResult Index()
    {
        var model = new AdminViewModel();
        return View(model);
    }

}