using Linkra.Domain.Common;
using Linkra.Domain.Users;

namespace Linkra.Domain.Workspaces;

public class WorkspaceMember : BaseEntity
{
    public Guid WorkspaceId { get; set;}
    public Workspace Workspace { get; set; } = null!;
    
    public Guid UserId { get; set;}
    public User User { get; set; } = null!;
    
    public WorkspaceRole Role { get; set;}
    
    
    public void Reactivate()
    {
        IsActive = true;
        Role = WorkspaceRole.Member;
    }
}