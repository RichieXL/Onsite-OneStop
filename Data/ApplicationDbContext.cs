using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Onsite_OneStop.Models;

namespace Onsite_OneStop.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Onsite_OneStop.Models.Contractor> Contractor { get; set; } = default!;
        public DbSet<Onsite_OneStop.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Onsite_OneStop.Models.Inquiry> Inquiry { get; set; } = default!;
        public DbSet<Onsite_OneStop.Models.Phase> Phase { get; set; } = default!;
        public DbSet<Onsite_OneStop.Models.Project> Project { get; set; } = default!;
        public DbSet<Onsite_OneStop.Models.Vendor> Vendor { get; set; } = default!;
    }
}
