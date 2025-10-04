using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Onsite_OneStop.Data;
using Onsite_OneStop.Models;

namespace Onsite_OneStop.Pages.Phases
{
    public class IndexModel : PageModel
    {
        private readonly Onsite_OneStop.Data.ApplicationDbContext _context;

        public IndexModel(Onsite_OneStop.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Phase> Phase { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Phase = await _context.Phase
                .Include(p => p.Project).ToListAsync();
        }
    }
}
