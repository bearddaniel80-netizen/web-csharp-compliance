using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[Route("")]
public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return Redirect("/index.html");
    }
}