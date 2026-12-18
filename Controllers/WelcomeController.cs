using Microsoft.AspNetCore.Mvc;

namespace MvcDemo.Controllers;

public class WelcomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Message"] = "Welcome to ASP.NET Core MVC!";
        return View();
    }
}

