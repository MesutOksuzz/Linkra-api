using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.Models.Requests;
using Linkra.Application.Features.Projects.Models.Responses;
using Linkra.Domain.Projects;
using Linkra.Domain.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Projects.CreateProject;

public record CreateProjectCommand(Guid WorkspaceId, CreateProjectRequest Request)
    : IRequest<ApiResponse<ProjectResponse>>;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ApiResponse<ProjectResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IWorkspaceAccessService workspaceAccessService;
    private readonly IMapper mapper;

    public CreateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IWorkspaceAccessService workspaceAccessService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.workspaceAccessService = workspaceAccessService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<ProjectResponse>> Handle(CreateProjectCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<ProjectResponse>("Kullanıcı bilgisi bulunamadı.");

        var membership = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, userId);
        if (membership == null)
            return new ApiResponse<ProjectResponse>("Workspace bulunamadı.");

        if (membership.Role != WorkspaceRole.Owner)
            return new ApiResponse<ProjectResponse>("Bu işlem için yetkiniz yok.");

        var code = request.Request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.ProjectRepository.AnyAsync(x => x.WorkspaceId == request.WorkspaceId && x.Code == code))
            return new ApiResponse<ProjectResponse>("Bu proje kodu bu workspace'te zatenn kullanılıyor.");
        
        var project = mapper.Map<Project>(request.Request);
        project.WorkspaceId = request.WorkspaceId;
        project.Code = code;
        project.Name = project.Name.Trim();
        project.Description = string.IsNullOrWhiteSpace(project.Description) ? null : project.Description.Trim();

        await unitOfWork.ProjectRepository.AddAsync(project);
        await unitOfWork.Complete(cancellationToken);

        return new ApiResponse<ProjectResponse>(mapper.Map<ProjectResponse>(project));

    }
}