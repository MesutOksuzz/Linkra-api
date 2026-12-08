using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.Models.Responses;
using MediatR;

namespace Linkra.Application.Features.Projects.GetWorkspaceProjects;

public record GetWorkspaceProjectsQuery(Guid WorkspaceId) : IRequest<ApiResponse<List<ProjectResponse>>>;

public class GetWorkspaceProjectsQueryHandler : IRequestHandler<GetWorkspaceProjectsQuery, ApiResponse<List<ProjectResponse>>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IWorkspaceAccessService workspaceAccessService;
    private readonly IMapper mapper;

    public GetWorkspaceProjectsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IWorkspaceAccessService workspaceAccessService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.workspaceAccessService = workspaceAccessService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<List<ProjectResponse>>> Handle(GetWorkspaceProjectsQuery request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<List<ProjectResponse>>("Kullanıcı bilgisi bulunamadı.");

        var membership = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, userId);
        if (membership == null)
            return new ApiResponse<List<ProjectResponse>>("Workspace bulunamadı.");

        var projects = await unitOfWork.ProjectRepository.GetAllAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.IsActive);

        var ordered = projects.OrderBy(x => x.Name).ToList();
        return new ApiResponse<List<ProjectResponse>>(mapper.Map<List<ProjectResponse>>(ordered));
    }
}