using Microsoft.AspNetCore.Mvc;

namespace Assignment01_MVC.Controllers;

[Route("results")]
public class ResultsController : Controller
{
    [HttpGet("json")]
    public IActionResult ShowJson()
    {
        var product = new
        {
            Id = 1,
            Name = "Laptop",
            Price = 15000
        };

        return Json(product);
    }

    [HttpGet("status/{code:int}")]
    public IActionResult ShowStatus(int code)
    {
        return StatusCode(code);
    }

}