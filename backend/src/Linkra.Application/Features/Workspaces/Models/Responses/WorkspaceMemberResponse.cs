namespace Linkra.Application.Features.Workspaces.Models.Responses;

public class WorkspaceMemberResponse
{
    public Guid UserId { get; set;}
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedDate { get; set; } 
}