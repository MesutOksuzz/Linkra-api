namespace Linkra.Application.Features.Projects.Models.Responses;

public class ProjectDetailResponse
{
    public Guid Id { get; set; }
    public Guid WorkspaceId { get; set; }
    public string WorkspaceName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string MyRole { get; set; } = string.Empty;
    public string InsertedUser { get; set; } = string.Empty;
    public DateTime InsertedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}