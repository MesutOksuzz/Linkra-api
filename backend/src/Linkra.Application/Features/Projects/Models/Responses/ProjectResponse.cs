namespace Linkra.Application.Features.Projects.Models.Responses;

public class ProjectResponse
{
    public Guid Id { get; set; } 
    public Guid WorkspaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime InsertedDate { get; set; }
}