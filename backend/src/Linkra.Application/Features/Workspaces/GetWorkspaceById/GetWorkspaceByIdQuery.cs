using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Workspaces.Models.Responses;
using MediatR;

namespace Linkra.Application.Features.Workspaces.GetWorkspaceById;

public record GetWorkspaceByIdQuery(Guid WorkspaceId) : IRequest<ApiResponse<WorkspaceDetailResponse>>;

public class GetWorkspaceByIdQueryHandler : IRequestHandler<GetWorkspaceByIdQuery,ApiResponse<WorkspaceDetailResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IWorkspaceAccessService workspaceAccessService;
    private readonly IMapper mapper;

    public GetWorkspaceByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IWorkspaceAccessService workspaceAccessService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.workspaceAccessService = workspaceAccessService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<WorkspaceDetailResponse>>
        Handle(GetWorkspaceByIdQuery request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<WorkspaceDetailResponse>("Kullanıcı bilgisi bulunamadı.");

        var membership = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, userId);
        if (membership == null)
            return new ApiResponse<WorkspaceDetailResponse>("Workspace bulunamadı.");

        var response = mapper.Map<WorkspaceDetailResponse>(membership);

        var members =
            await unitOfWork.WorkspaceMemberRepository.GetAllAsync(x =>
                x.WorkspaceId == request.WorkspaceId && x.IsActive);
        response.MemberCount = members.Count;

        return new ApiResponse<WorkspaceDetailResponse>(response);

    }      
}