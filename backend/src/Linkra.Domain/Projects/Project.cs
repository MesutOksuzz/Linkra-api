using Linkra.Domain.Common;
using Linkra.Domain.Workspaces;

namespace Linkra.Domain.Projects;

public class Project : BaseEntity
{
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int NextItemNumber { get; set; } = 1;
}