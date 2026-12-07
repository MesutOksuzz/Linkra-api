using Linkra.Domain.Workspaces;

namespace Linkra.Application.Common.Interfaces;

public interface IWorkspaceAccessService
{
    Task<WorkspaceMember?> GetActiveMembershipAsync(Guid workspaceId, Guid userId);
}