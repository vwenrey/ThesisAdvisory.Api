using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ThesisAdvisory.Api.Hubs;

[Authorize]
public class ThesisHub : Hub
{
    public static string GetProjectGroup(Guid projectId) => $"project-{projectId}";

    public async Task JoinProjectGroup(Guid projectId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, GetProjectGroup(projectId));
    }

    public async Task LeaveProjectGroup(Guid projectId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetProjectGroup(projectId));
    }
}