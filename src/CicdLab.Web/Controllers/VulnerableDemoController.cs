using Microsoft.AspNetCore.Mvc;

namespace CicdLab.Web.Controllers;

// [2026-12-21] LAB ONLY - DO NOT MERGE.
// Intentionally insecure code used to check that CodeQL reports findings on a pull request.
// This branch/PR is closed and deleted after the experiment. Never deploy this.
public class VulnerableDemoController : Controller
{
    // Path traversal: user input is used in a file path without validation.
    [HttpGet("/demo/file")]
    public IActionResult ReadFile(string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "files", name);
        return Content(System.IO.File.ReadAllText(path));
    }

    // Open redirect: user-controlled URL is used as the redirect target.
    [HttpGet("/demo/go")]
    public IActionResult Go(string url)
    {
        return Redirect(url);
    }

    // Reflected XSS: user input is written into HTML without encoding.
    [HttpGet("/demo/hello")]
    public IActionResult Hello(string name)
    {
        return Content("<h1>Hello " + name + "</h1>", "text/html");
    }
}
