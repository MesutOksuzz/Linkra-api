using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.Models.Requests;
using Linkra.Application.Features.Projects.Models.Responses;
using Linkra.Domain.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Projects.UpdateProject;

public record UpdateProjectCommand(Guid ProjectId, UpdateProjectRequest Request) : IRequest<ApiResponse<ProjectDetailResponse>>;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, ApiResponse<ProjectDetailResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IProjectAccessService projectAccessService;
    private readonly IMapper mapper;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IProjectAccessService projectAccessService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.projectAccessService = projectAccessService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<ProjectDetailResponse>> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<ProjectDetailResponse>("Kullanıcı bilgisi bulunamadı.");

        var access = await projectAccessService.GetAccessAsync(request.ProjectId, userId);
        if (access == null)
            return new ApiResponse<ProjectDetailResponse>("Proje bulunamadı.");

        if (access.Membership.Role != WorkspaceRole.Owner)
            return new ApiResponse<ProjectDetailResponse>("Bu işlem için yetkiniz yok.");

        var project = access.Project;
        var code = ProjectCode.Normalize(request.Request.Code);

        if (code != project.Code &&
            await unitOfWork.ProjectRepository.AnyAsync(x => x.WorkspaceId == project.WorkspaceId && x.Code == code))
            return new ApiResponse<ProjectDetailResponse>("Bu proje kodu bu workspace'te zaten kullanılıyor.");

        project.Name = request.Request.Name.Trim();
        project.Code = code;
        project.Description = string.IsNullOrWhiteSpace(request.Request.Description) ? null : request.Request.Description.Trim();

        await unitOfWork.Complete(cancellationToken);

        return new ApiResponse<ProjectDetailResponse>(mapper.Map<ProjectDetailResponse>(access));
    }
}