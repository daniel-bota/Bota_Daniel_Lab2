using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bota_Daniel_Lab2.Data;
using Bota_Daniel_Lab2.Models;

namespace Bota_Daniel_Lab2.Pages.BookPages
{
    public class IndexModel : PageModel
    {
        private readonly Bota_Daniel_Lab2Context _context;

        public IndexModel(Bota_Daniel_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;
        public BookData BookD { get; set; } = default!;
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            BookD.Books = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories!)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value)
                    .Single();
                BookD.Categories = book.BookCategories?.Select(s => s.Category)
                    ?? Enumerable.Empty<Category>();
            }
        }
    }
}
