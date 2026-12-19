using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers;

[Route("/api/clock")]
public class ClockController : ControllerBase
{
    [HttpGet("time")]
    public IActionResult Time()
    {
        return Ok(DateTime.Now.ToString());
    }
}