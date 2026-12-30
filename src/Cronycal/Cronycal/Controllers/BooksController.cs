using Cronycal.Data.Entities;
using Cronycal.Data.Services;
using Cronycal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cronycal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBooksService booksService;

    public BooksController(IBooksService booksService)
    {
        this.booksService = booksService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Models.Book>>> GetBooks()
    {
        IReadOnlyList<Data.Entities.Book> books = await booksService.GetBooks();

        return Ok(
            books.Select(b => new Models.Book
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                StartedOn = b.StartedOn,
                FinishedOn = b.FinishedOn,
            })
        );
    }

    [HttpPost]
    public async Task<ActionResult> AddBook(Models.Book bookToAdd)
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

        await booksService.AddBook(book);

        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateBook(Models.Book updatedBook)
    {
        Data.Entities.Book book = new Data.Entities.Book
        {
            Id = updatedBook.Id,
            Title = updatedBook.Title,
            Author = updatedBook.Author,
            ISBN = updatedBook.ISBN,
            StartedOn = updatedBook.StartedOn,
            FinishedOn = updatedBook.FinishedOn,
        };

        await booksService.UpdateBook(book);

        return Ok();
    }

    [HttpDelete("{bookId:int}")]
    public async Task<ActionResult> DeleteBook(int bookId)
    {
        await booksService.DeleteBook(bookId);

        return Ok();
    }
}
