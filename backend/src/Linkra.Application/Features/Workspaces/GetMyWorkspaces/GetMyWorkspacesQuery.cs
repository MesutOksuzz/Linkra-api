using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models.Responses.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Workspaces.GetMyWorkspaces;

public record GetMyWorkspacesQuery : IRequest<ApiResponse<List<WorkspaceResponse>>>;

public class GetMyWorkspacesQueryHandler : IRequestHandler<GetMyWorkspacesQuery,ApiResponse<List<WorkspaceResponse>>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IMapper mapper;

    public GetMyWorkspacesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.mapper = mapper;
    }
    public async Task<ApiResponse<List<WorkspaceResponse>>> Handle(GetMyWorkspacesQuery request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<List<WorkspaceResponse>>("Kullanıcı bilgisi bulunamadı.");

        var memberships = await unitOfWork.WorkspaceMemberRepository.GetAllAsync(
            x => x.UserId == userId && x.IsActive && x.Workspace.IsActive,
            "Workspace");

        var response = mapper.Map<List<WorkspaceResponse>>(memberships.OrderBy(x => x.Workspace.Name).ToList());
        return new ApiResponse<List<WorkspaceResponse>>(response);
    }
}

    
