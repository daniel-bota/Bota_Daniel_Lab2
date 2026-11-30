using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Bota_Daniel_Lab2.Data;
using Bota_Daniel_Lab2.Models;

namespace Bota_Daniel_Lab2.Pages_PublisherPages
{
    public class CreateModel : PageModel
    {
        private readonly Bota_Daniel_Lab2.Data.Bota_Daniel_Lab2Context _context;

        public CreateModel(Bota_Daniel_Lab2.Data.Bota_Daniel_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Publisher Publisher { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Publisher.Add(Publisher);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
