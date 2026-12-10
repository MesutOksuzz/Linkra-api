using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;

namespace Linkra.Application.Common.Services;

public class ProjectAccessService : IProjectAccessService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IWorkspaceAccessService workspaceAccessService;

    public ProjectAccessService(IUnitOfWork unitOfWork, IWorkspaceAccessService workspaceAccessService)
    {
        this.unitOfWork = unitOfWork;
        this.workspaceAccessService = workspaceAccessService;
    }
    public async Task<ProjectAccess?> GetAccessAsync(Guid projectId, Guid userId)
    {
        var projects = await unitOfWork.ProjectRepository.GetAllAsync(x => x.Id == projectId && x.IsActive);
        var project = projects.FirstOrDefault();
        if (project == null)
            return null;

        var membership = await workspaceAccessService.GetActiveMembershipAsync(project.WorkspaceId, userId);
        if (membership == null)
            return null;

        return new ProjectAccess(project, membership);
    }
}