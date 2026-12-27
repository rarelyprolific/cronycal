using Cronycal.Data;
using Cronycal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
    public async Task<ActionResult<IReadOnlyList<Book>>> GetBooks()
    {
        IReadOnlyList<Book> books = await database
            .Books.Select(b => new Book
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                StartedOn = b.StartedOn,
                FinishedOn = b.FinishedOn,
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpPost]
    public async Task<ActionResult> AddBook(Book bookToAdd)
    {
        Data.Entities.Book book = new Data.Entities.Book
        {
            Id = bookToAdd.Id,
            Title = bookToAdd.Title,
            Author = bookToAdd.Author,
            ISBN = bookToAdd.ISBN,
            StartedOn = bookToAdd.StartedOn,
            FinishedOn = bookToAdd.FinishedOn,
        };

        database.Books.Add(book);
        await database.SaveChangesAsync();

        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateBook(Book updatedBook)
    {
        var bookToUpdate = await database
            .Books.Where(b => b.Id == updatedBook.Id)
            .SingleOrDefaultAsync();

        if (bookToUpdate == null)
        {
            return NotFound();
        }

        bookToUpdate.Title = updatedBook.Title;
        bookToUpdate.Author = updatedBook.Author;
        bookToUpdate.ISBN = updatedBook.ISBN;
        bookToUpdate.StartedOn = updatedBook.StartedOn;
        bookToUpdate.FinishedOn = updatedBook.FinishedOn;

        await database.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("{bookId:int}")]
    public async Task<ActionResult> DeleteBook(int bookId)
    {
        await database.Books.Where(b => b.Id == bookId).ExecuteDeleteAsync();

        return Ok();
    }
}
