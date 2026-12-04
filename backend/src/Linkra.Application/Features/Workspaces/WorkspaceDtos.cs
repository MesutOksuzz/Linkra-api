namespace Linkra.Application.Features.Workspaces;

public class CreateWorkspaceRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class WorkspaceResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string MyRole { get; set; } = string.Empty;
    public DateTime InsertedDate { get; set; }
}