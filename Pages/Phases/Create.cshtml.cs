using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Onsite_OneStop.Data;
using Onsite_OneStop.Models;

namespace Onsite_OneStop.Pages.Phases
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
        ViewData["ProjectId"] = new SelectList(_context.Set<Project>(), "Id", "Location");
            return Page();
        }

        [BindProperty]
        public Phase Phase { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Phase.Add(Phase);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
