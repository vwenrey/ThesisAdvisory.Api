using Microsoft.EntityFrameworkCore;
using ThesisAdvisory.Api.Data;
using ThesisAdvisory.Api.DTOs;
using ThesisAdvisory.Api.Entities;
using ThesisAdvisory.Api.Interfaces;

namespace ThesisAdvisory.Api.Services;

public sealed class ProjectService(ThesisDbContext dbContext) : IProjectService
{
    public async Task<PagedResult<ProjectResponseDto>> GetAllAsync(
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = dbContext.Projects
            .AsNoTracking()
            .Include(p => p.Milestones)
            .OrderByDescending(p => p.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var projects = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = projects.Select(MapToResponseDto).ToList();

        return new PagedResult<ProjectResponseDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<ProjectResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(p => p.Milestones)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return project is null ? null : MapToResponseDto(project);
    }

    public async Task<ProjectResponseDto> CreateAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = new ThesisProject
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Summary = request.Summary,
            AdvisorId = request.AdvisorId,
            Status = "Draft",
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(project);
    }

    public async Task<ProjectResponseDto?> UpdateStatusAsync(
        Guid id,
        UpdateProjectStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var project = await dbContext.Projects
            .Include(p => p.Milestones)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (project is null)
            return null;

        project.Status = request.Status;
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(project);
    }

    public async Task<MilestoneResponseDto> AddMilestoneAsync(
        Guid projectId,
        CreateMilestoneDto request,
        CancellationToken cancellationToken = default)
    {
        var projectExists = await dbContext.Projects
            .AnyAsync(p => p.Id == projectId, cancellationToken);

        if (!projectExists)
            throw new KeyNotFoundException($"Proje bulunamadı: {projectId}");

        var milestone = new Milestone
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            StageName = request.StageName,
            ProgressNote = request.ProgressNote,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Milestones.Add(milestone);
        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToMilestoneDto(milestone);
    }

    public async Task<MilestoneResponseDto?> ReviewMilestoneAsync(
        Guid projectId,
        Guid milestoneId,
        ReviewMilestoneDto request,
        CancellationToken cancellationToken = default)
    {
        var milestone = await dbContext.Milestones
            .FirstOrDefaultAsync(m => m.Id == milestoneId && m.ProjectId == projectId, cancellationToken);

        if (milestone is null)
            return null;

        milestone.Status = request.Status;
        milestone.AdvisorFeedback = request.AdvisorFeedback;

        await dbContext.SaveChangesAsync(cancellationToken);

        return MapToMilestoneDto(milestone);
    }

    private static ProjectResponseDto MapToResponseDto(ThesisProject project) =>
        new(
            project.Id,
            project.Title,
            project.Summary,
            project.Status,
            project.StudentId,
            project.AdvisorId,
            project.CreatedAt,
            project.Milestones.Select(MapToMilestoneDto).ToList());

    private static MilestoneResponseDto MapToMilestoneDto(Milestone milestone) =>
        new(
            milestone.Id,
            milestone.ProjectId,
            milestone.StageName,
            milestone.ProgressNote,
            milestone.AdvisorFeedback,
            milestone.Status,
            milestone.CreatedAt);
}