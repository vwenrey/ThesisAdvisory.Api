using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThesisAdvisory.Api.DTOs;
using ThesisAdvisory.Api.Entities;
using ThesisAdvisory.Api.Interfaces;

using Microsoft.AspNetCore.SignalR;
using ThesisAdvisory.Api.Hubs;
namespace ThesisAdvisory.Api.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
public sealed class ProjectsController(IProjectService projectService, IHubContext<ThesisHub> hubContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProjectResponseDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var result = await projectService.GetAllAsync(pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await projectService.GetByIdAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Student},{Roles.Advisor},{Roles.Admin}")]
    public async Task<ActionResult<ProjectResponseDto>> Create(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var created = await projectService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = $"{Roles.Advisor},{Roles.Admin}")]
    public async Task<ActionResult<ProjectResponseDto>> UpdateStatus(
        Guid id,
        [FromBody] UpdateProjectStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await projectService.UpdateStatusAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpPost("{id:guid}/milestones")]
    [Authorize(Roles = $"{Roles.Student},{Roles.Advisor},{Roles.Admin}")]
    public async Task<ActionResult<MilestoneResponseDto>> AddMilestone(
        Guid id,
        [FromBody] CreateMilestoneDto request,
        CancellationToken cancellationToken)
    {
        var created = await projectService.AddMilestoneAsync(id, request, cancellationToken);
        return created is null ? NotFound() : Ok(created);
    }

    [HttpPatch("{id:guid}/milestones/{milestoneId:guid}/review")]
    [Authorize(Roles = $"{Roles.Advisor},{Roles.Admin}")]
    public async Task<ActionResult<MilestoneResponseDto>> ReviewMilestone(
        Guid id,
        Guid milestoneId,
        [FromBody] ReviewMilestoneDto request,
        CancellationToken cancellationToken)
    {
        var reviewed = await projectService.ReviewMilestoneAsync(id, milestoneId, request, cancellationToken);
        if (reviewed is null) return NotFound();
        await hubContext.Clients.Group(ThesisHub.GetProjectGroup(id)).SendAsync("MilestoneReviewed", reviewed, cancellationToken);
        return Ok(reviewed);
    }
}
