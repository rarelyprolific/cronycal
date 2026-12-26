using Cronycal.Data;
using Microsoft.AspNetCore.Mvc;

namespace Cronycal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly CronycalContext database;

    public BooksController(CronycalContext database)
    {
        this.database = database;
    }

    [HttpGet]
    public ActionResult<string> SayHello()
    {
        int bookCount = database.Books.Count();

        return Ok($"hello! there are {bookCount} books!");
    }
}
