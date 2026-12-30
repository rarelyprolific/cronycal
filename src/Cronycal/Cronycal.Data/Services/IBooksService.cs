using Cronycal.Data.Entities;

namespace Cronycal.Data.Services
{
    public interface IBooksService
    {
        Task AddBook(Book bookToAdd);
        Task DeleteBook(int bookId);
        Task<IReadOnlyList<Book>> GetBooks();
        Task UpdateBook(Book updatedBook);
    }
}
