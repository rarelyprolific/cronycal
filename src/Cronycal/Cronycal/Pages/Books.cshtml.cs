using Cronycal.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cronycal.Pages
{
    public class BooksModel : PageModel
    {
        private readonly BooksContext booksContext;

        public BooksModel(BooksContext booksContext)
        {
            this.booksContext = booksContext;
        }

        public string StatusMessage { get; set; } = "Your books page.";

        public int BookCount { get; set; }

        public void OnGet()
        {
            this.BookCount = booksContext.Books.Count();
        }
    }
}
