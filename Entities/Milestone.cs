namespace ThesisAdvisory.Api.Entities
{
    public class Milestone
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public string ProgressNote { get; set; } = string.Empty;
        public string? AdvisorFeedback { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, RevisionRequested
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Bağlı olduğu proje
        public ThesisProject? Project { get; set; }
    }
}