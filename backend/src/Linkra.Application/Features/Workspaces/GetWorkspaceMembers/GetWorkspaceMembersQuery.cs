using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Workspaces.Models.Responses;
using Linkra.Domain.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Workspaces.GetWorkspaceMembers;

public record GetWorkspaceMembersQuery(Guid WorkspaceId) : IRequest<ApiResponse<List<WorkspaceMemberResponse>>>;

public class
    GetWorkspaceMembersQueryHandler : IRequestHandler<GetWorkspaceMembersQuery,
    ApiResponse<List<WorkspaceMemberResponse>>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IWorkspaceAccessService workspaceAccessService;
    private readonly IMapper mapper;

    public GetWorkspaceMembersQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IWorkspaceAccessService workspaceAccessService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.workspaceAccessService = workspaceAccessService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<List<WorkspaceMemberResponse>>> Handle(GetWorkspaceMembersQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<List<WorkspaceMemberResponse>>("Kullanıcı bilgisi bulunamadı.");

        var membership = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, userId);
        if (membership == null)
            return new ApiResponse<List<WorkspaceMemberResponse>>("Workspace bulunamadı.");

        var members = await unitOfWork.WorkspaceMemberRepository.GetAllAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.IsActive,
            "User");

        var ordered = members
            .OrderBy(x => x.Role == WorkspaceRole.Owner ? 0 : 1)
            .ThenBy(x => x.User.FirstName)
            .ThenBy(x => x.User.LastName)
            .ToList();

        return new ApiResponse<List<WorkspaceMemberResponse>>(mapper.Map<List<WorkspaceMemberResponse>>(ordered));
    }
}