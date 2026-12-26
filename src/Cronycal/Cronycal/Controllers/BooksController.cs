using Microsoft.AspNetCore.Mvc;

namespace Cronycal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    [HttpGet]
    public ActionResult<string> SayHello()
    {
        return Ok("hello!");
    }
}
