using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Onsite_OneStop.Data;
using Onsite_OneStop.Models;

namespace Onsite_OneStop.Pages.Contractors
{
    public class CreateModel : PageModel
    {
        private readonly Onsite_OneStop.Data.ApplicationDbContext _context;

        public CreateModel(Onsite_OneStop.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Contractor Contractor { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Contractor.Add(Contractor);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
