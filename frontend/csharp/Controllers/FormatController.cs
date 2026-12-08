using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[Route("format")]
public class FormatController : Controller
{
    [HttpGet("{name}")]
    public IActionResult Index(string name)
    {
        var allowedFormats = new[]
        {
            "github",
            "html",
            "json",
            "markdown",
            "pdf"
        };

        if (!allowedFormats.Contains(
            name,
            StringComparer.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        var filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "format",
            $"{name}.html");

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        return PhysicalFile(filePath, "text/html");
    }
} 