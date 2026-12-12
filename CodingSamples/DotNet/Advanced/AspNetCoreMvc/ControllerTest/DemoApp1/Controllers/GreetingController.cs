using DemoApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers;

public class GreetingController : Controller
{
    public IActionResult Clock()
    {
        return Content(DateTime.Now.ToString());
    }

    public IActionResult Greet(string id, [FromServices] ISimpleCounter counting)
    {
        var info = new
        {
            VisitorName = id,
            GreetCount = counting.CountNext(id)
        };
        string browser = Request.Headers.UserAgent;
        if(browser.Contains("Mobile"))
            return View("~/Views/Hello.cshtml", info);
        return View("~/Views/Welcome.cshtml", info);
    }
}