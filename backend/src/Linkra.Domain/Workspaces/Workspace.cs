using Linkra.Domain.Common;

namespace Linkra.Domain.Workspaces;

public class Workspace : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set;}

    public List<WorkspaceMember> Members { get; set; } = new();

}