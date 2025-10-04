using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Onsite_OneStop.Models
{
    public class Contractor
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [DisplayName("Contractor Name")]
        public string Name { get; set; } = default!;

        [Required]
        [DisplayName("Service Category")]
        public string ServiceCategory { get; set; } = default!;  // Civil, Interior, Landscaping, MEP

        [Required, Range(0, 50)]
        [DisplayName("Experience (Years)")]
        public int ExperienceYears { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }

        [Required, Phone]
        public string? Phone { get; set; }
        public ICollection<ProjectContractor> ProjectContracts { get; set; } = new List<ProjectContractor>();
    }
}
