using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Onsite_OneStop.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string? Name { get; set; }
        [Required, StringLength(50)]
        public string? Email { get; set; }
        [Required, Phone ]
        [DisplayName("Phone Number")]
        public string? Phone { get; set; }
        [StringLength(100)]
        public string? Address { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
    }
}
