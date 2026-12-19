using DemoApp.Models;
using DemoApp.Tourism;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Controllers;

[Route("/api/feedbacks")]
[ApiController]
public class SiteController : ControllerBase
{
    [HttpGet("{limit=1}")]
    public ActionResult<Visitor[]> ReadVisits(int limit, SiteModel model)
    {
        var selection = from v in model.FetchVisitors()
            where v.Rating >= limit
            select v;
        if(selection.Any())
            return selection.ToArray();
        return NotFound();
    }

    [HttpPut]
    public IActionResult UpdateVisit(Feedback input, SiteModel model)
    {
        model.AcceptVisit(input.Person, input.Ranking);
        return Ok();
    }
}