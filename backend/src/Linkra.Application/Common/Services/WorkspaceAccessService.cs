using Linkra.Application.Common.Interfaces;
using Linkra.Domain.Workspaces;

namespace Linkra.Application.Common.Services;

public class WorkspaceAccessService : IWorkspaceAccessService
{
    private readonly IUnitOfWork unitOfWork;

    public WorkspaceAccessService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<WorkspaceMember?> GetActiveMembershipAsync(Guid workspaceId, Guid userId)
    {
        var memberships = await unitOfWork.WorkspaceMemberRepository.GetAllAsync(
            x => x.WorkspaceId == workspaceId && x.UserId == userId && x.IsActive && x.Workspace.IsActive,
            "Workspace");
        return memberships.FirstOrDefault();
    }
}