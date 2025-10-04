using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Onsite_OneStop.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = default!;

        [Required, StringLength(100)]
        public string Location { get; set; } = default!;

        [DataType(DataType.Date)]
        [DisplayName("Start Date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayName("End Date")]
        public DateTime? EndDate { get; set; }

        [Required]
        [DisplayName("Project Status")]
        public string Status { get; set; } = "Planned";

        [Range(0, int.MaxValue)]
        public decimal Budget { get; set; }

        public Customer? Customer { get; set; } = default!;
        public ICollection<ProjectContractor> ProjectContracts { get; set; } = new List<ProjectContractor>();
        public ICollection<ProjectVendor> ProjectVendors { get; set; } = new List<ProjectVendor>();

    }
}
