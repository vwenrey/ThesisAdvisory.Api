using System.ComponentModel.DataAnnotations;

namespace ThesisAdvisory.Api.DTOs;

public sealed record CreateProjectRequest(
    [Required, StringLength(200, MinimumLength = 3)] string Title,
    [Required, StringLength(2000, MinimumLength = 5)] string Summary,
    [Required] Guid AdvisorId);

public sealed record UpdateProjectStatusRequest(
    [Required, RegularExpression("Draft|InReview|RevisionRequired|Approved|Rejected")] string Status);