namespace Onsite_OneStop.Models
{
    public class ProjectVendor
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; } = default!;

        public int VendorId { get; set; }
        public Vendor Vendor { get; set; } = default!;

        // Extra fields (optional)
        public string? SuppliedItems { get; set; }
        public decimal? ContractValue { get; set; }
        public DateTime? DeliveryDate { get; set; }
    }
}
