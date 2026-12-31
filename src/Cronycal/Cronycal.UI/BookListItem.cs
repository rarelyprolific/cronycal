using Cronycal.Data.Entities;

namespace Cronycal.UI;

public sealed class BookListItem
{
    public int Id { get; }

    public string Title { get; }

    public string Author { get; }

    public string Status { get; }

    public BookListItem(Book book)
    {
        Id = book.Id;
        Title = book.Title;
        Author = book.Author;

        Status =
            book.FinishedOn.HasValue ? "Finished"
            : book.StartedOn.HasValue ? "Reading"
            : "Not started";
    }
}
