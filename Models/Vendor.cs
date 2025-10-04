using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Onsite_OneStop.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [DisplayName("Vendor Name")]
        public string Name { get; set; } = default!;

        [Required]
        [DisplayName("Service Category")]
        public string ServiceCategory { get; set; } = default!;  // Materials, Furniture, Lighting

        [StringLength(100)]
        [DisplayName("Contact Info")]
        public string? ContactInfo { get; set; }

        [Range(0, 5)]
        public double? Rating { get; set; }
        public ICollection<ProjectVendor> ProjectVendors { get; set; } = new List<ProjectVendor>();

    }
}
