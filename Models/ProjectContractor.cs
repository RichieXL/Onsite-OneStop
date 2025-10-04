namespace Onsite_OneStop.Models
{
    public class ProjectContractor

    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; } = default!;

        public int ContractorId { get; set; }
        public Contractor Contractor { get; set; } = default!;

        // Extra fields (optional)
        public string? Role { get; set; } // e.g., "General Contractor", "Subcontractor"
        public decimal? ContractAmount { get; set; }
    }
}
