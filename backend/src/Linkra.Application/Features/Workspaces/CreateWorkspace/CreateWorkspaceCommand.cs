using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models.Requests.Workspaces;
using Linkra.Application.Features.Auth.Models.Responses.Workspaces;
using Linkra.Domain.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Workspaces.CreateWorkspace;

public record CreateWorkspaceCommand(CreateWorkspaceRequest Request) : IRequest<ApiResponse<WorkspaceResponse>>;

public class CreateWorkspaceCommandHandler : IRequestHandler<CreateWorkspaceCommand,ApiResponse<WorkspaceResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IMapper mapper;

    public CreateWorkspaceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<WorkspaceResponse>> Handle(CreateWorkspaceCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<WorkspaceResponse>("Kullanıcı bilgisi bulunamadı.");

        var workspace = mapper.Map<Workspace>(request.Request);
        workspace.Name = workspace.Name.Trim();
        workspace.Description = string.IsNullOrWhiteSpace(workspace.Description) ? null : workspace.Description.Trim();

        var ownerMembership = new WorkspaceMember
        {
            UserId = userId,
            Role = WorkspaceRole.Owner,
            Workspace = workspace
        };
        workspace.Members.Add(ownerMembership);

        await unitOfWork.WorkspaceRepository.AddAsync(workspace);
        await unitOfWork.Complete(cancellationToken);

        return new ApiResponse<WorkspaceResponse>(mapper.Map<WorkspaceResponse>(ownerMembership));
    }
}