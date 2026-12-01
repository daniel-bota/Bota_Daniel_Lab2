using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bota_Daniel_Lab2.Data;
using Bota_Daniel_Lab2.Models;

namespace Bota_Daniel_Lab2.Pages_AuthorPages
{
    public class IndexModel : PageModel
    {
        private readonly Bota_Daniel_Lab2.Data.Bota_Daniel_Lab2Context _context;

        public IndexModel(Bota_Daniel_Lab2.Data.Bota_Daniel_Lab2Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
