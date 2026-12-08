using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[Route("feature")]
public class FeatureController : Controller
{
    private static readonly string[] AllowedFeatures =
    {
        "cache",
        "failfast",
        "failfast-query",
        "profile",
        "retry"
    };

    [HttpGet("{name}")]
    public IActionResult Index(string name)
    {
        if (!AllowedFeatures.Contains(
            name,
            StringComparer.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        var filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "feature",
            $"{name}.html");

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        return PhysicalFile(filePath, "text/html");
    }
}