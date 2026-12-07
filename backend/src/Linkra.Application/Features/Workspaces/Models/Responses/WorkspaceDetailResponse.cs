namespace Linkra.Application.Features.Workspaces.Models.Responses;

public class WorkspaceDetailResponse
{
    public Guid Id { get; set;}
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set;}
    public string? MyRole { get; set; } = string.Empty;
    public int MemberCount { get; set;}
    public string InsertedUser { get; set; } = string.Empty;
    public DateTime InsertedDate { get; set;}
}