namespace Onsite_OneStop.Models
{
    public class Phase
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!; // e.g., "Design", "Construction", "Finishing"
        public string Status { get; set; } = "Not Started"; // e.g., "Not Started", "In Progress", "Completed"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public string ProjectName { get; set; } = default!;

    }
}
