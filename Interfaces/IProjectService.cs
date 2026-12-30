using ThesisAdvisory.Api.DTOs;

namespace ThesisAdvisory.Api.Interfaces;

public interface IProjectService
{
    Task<PagedResult<ProjectResponseDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);
    Task<ProjectResponseDto?> UpdateStatusAsync(Guid id, UpdateProjectStatusRequest request, CancellationToken cancellationToken = default);
    Task<MilestoneResponseDto> AddMilestoneAsync(Guid projectId, CreateMilestoneDto request, CancellationToken cancellationToken = default);
    Task<MilestoneResponseDto?> ReviewMilestoneAsync(Guid projectId, Guid milestoneId, ReviewMilestoneDto request, CancellationToken cancellationToken = default);
}