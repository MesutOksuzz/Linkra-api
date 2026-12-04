namespace Linkra.Application.Features.Workspaces.Models.Requests;

public class CreateWorkspaceRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}