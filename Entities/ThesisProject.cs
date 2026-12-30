namespace ThesisAdvisory.Api.Entities
{
    public class ThesisProject
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Status { get; set; } = "Draft"; 
        public Guid StudentId { get; set; }
        public Guid AdvisorId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Milestone> Milestones { get; set; } = new();
    }
}