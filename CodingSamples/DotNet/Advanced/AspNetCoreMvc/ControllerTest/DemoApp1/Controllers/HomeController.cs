using DemoApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers;

public class HomeController(SiteModel model) : Controller
{
    public IActionResult Index()
    {
        var visitors = model.FetchVisitors();
        //using ~/Views/[current-controller-name]/[current-method-name].cshtml
        return View(visitors);
    }
}