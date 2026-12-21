using CicdLab.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CicdLab.Web.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    private readonly ICrNumberParser _parser;

    public HealthController(ICrNumberParser parser)
    {
        _parser = parser;
    }

    // Used by the deploy step to confirm the site is up.
    [HttpGet("/health")]
    public IActionResult Get() => Ok(new { status = "ok" });

    // Demo endpoint: GET /cr?text=Fix login CR-12345
    [HttpGet("/cr")]
    public IActionResult Cr([FromQuery] string? text)
        => _parser.TryParse(text, out var cr) ? Ok(new { cr }) : NotFound();
}
