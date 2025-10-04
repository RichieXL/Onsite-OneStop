using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Onsite_OneStop.Models
{
    public class Inquiry
    {
        public Inquiry() { }
        public int Id { get; set; }
        [DisplayName("Project Type")]
        public string? ProjectType { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("How Long do you Want the Project to Last")]
        public String? EstimatedDuration { get; set; }
        [Required]
        public int? Bugdet { get; set; }

        public string? Description { get; set; }

        public Customer? Customer { get; set; }
    }
}
