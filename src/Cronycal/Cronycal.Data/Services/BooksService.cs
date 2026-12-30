using Cronycal.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cronycal.Data.Services;

public class BooksService : IBooksService
{
    private readonly CronycalContext database;

    public BooksService(CronycalContext database)
    {
        this.database = database;
    }

    public async Task<IReadOnlyList<Book>> GetBooks()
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

        return books;
    }

    public async Task AddBook(Book bookToAdd)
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
    }

    public async Task UpdateBook(Book updatedBook)
    {
        var bookToUpdate = await database
            .Books.Where(b => b.Id == updatedBook.Id)
            .SingleOrDefaultAsync();

        if (bookToUpdate == null)
        {
            throw new KeyNotFoundException(updatedBook.Id.ToString());
        }

        bookToUpdate.Title = updatedBook.Title;
        bookToUpdate.Author = updatedBook.Author;
        bookToUpdate.ISBN = updatedBook.ISBN;
        bookToUpdate.StartedOn = updatedBook.StartedOn;
        bookToUpdate.FinishedOn = updatedBook.FinishedOn;

        await database.SaveChangesAsync();
    }

    public async Task DeleteBook(int bookId)
    {
        await database.Books.Where(b => b.Id == bookId).ExecuteDeleteAsync();
    }
}
