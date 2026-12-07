using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Domain.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Workspaces.RemoveWorkspaceMember;

public record RemoveWorkspaceMemberCommand(Guid WorkspaceId, Guid UserId) : IRequest<ApiResponse>;

public class RemoveWorkspaceMemberCommandHandler : IRequestHandler<RemoveWorkspaceMemberCommand, ApiResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IWorkspaceAccessService workspaceAccessService;

    public RemoveWorkspaceMemberCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IWorkspaceAccessService workspaceAccessService)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.workspaceAccessService = workspaceAccessService;
    }

    public async Task<ApiResponse> Handle(RemoveWorkspaceMemberCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse("Kullanıcı bilgisi bulunamadı.");

        var membership = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, userId);
        if (membership == null)
            return new ApiResponse("Workspace bulunamadı.");

        if (membership.Role != WorkspaceRole.Owner)
            return new ApiResponse("Bu işlem için yetkiniz yok.");

        if (request.UserId == userId)
            return new ApiResponse("Workspace sahibi kendini workspace'ten çıkaramaz.");

        var target = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, request.UserId);
        if (target == null)
            return new ApiResponse("Üye bulunamadı.");

        unitOfWork.WorkspaceMemberRepository.Delete(target);
        await unitOfWork.Complete(cancellationToken);

        return new ApiResponse();
    }
}