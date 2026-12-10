namespace Linkra.Application.Features.Projects.Models.Requests;

public class UpdateProjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
}