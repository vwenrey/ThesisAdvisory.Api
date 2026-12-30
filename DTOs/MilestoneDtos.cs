using System.ComponentModel.DataAnnotations;

namespace ThesisAdvisory.Api.DTOs;

public sealed record MilestoneResponseDto(
    Guid Id,
    Guid ProjectId,
    string StageName,
    string ProgressNote,
    string? AdvisorFeedback,
    string Status,
    DateTime CreatedAt);

public sealed record ProjectResponseDto(
    Guid Id,
    string Title,
    string Summary,
    string Status,
    Guid StudentId,
    Guid AdvisorId,
    DateTime CreatedAt,
    IReadOnlyList<MilestoneResponseDto> Milestones);

public sealed record CreateProjectDto(
    [Required, StringLength(200, MinimumLength = 3)] string Title,
    [Required, StringLength(2000, MinimumLength = 5)] string Summary,
    [Required] Guid AdvisorId);

public sealed record UpdateProjectStatusDto(
    [Required, RegularExpression("Draft|InReview|RevisionRequired|Approved|Rejected")] string Status);

public sealed record CreateMilestoneDto(
    [Required, StringLength(150, MinimumLength = 2)] string StageName,
    [Required, StringLength(2000, MinimumLength = 2)] string ProgressNote);

public sealed record ReviewMilestoneDto(
    [Required, RegularExpression("Pending|InReview|Approved|Rejected|RevisionRequired")] string Status,
    [StringLength(2000)] string? AdvisorFeedback);