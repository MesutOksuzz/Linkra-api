using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Workspaces.Models.Requests;
using Linkra.Application.Features.Workspaces.Models.Responses;
using Linkra.Domain.Workspaces;
using MediatR;

namespace Linkra.Application.Features.Workspaces.AddWorkspaceMember;

public record AddWorkspaceMemberCommand(Guid WorkspaceId, AddWorkspaceMemberRequest Request) : IRequest<ApiResponse<WorkspaceMemberResponse>>;

public class AddWorkspaceMemberCommandHandler : IRequestHandler<AddWorkspaceMemberCommand, ApiResponse<WorkspaceMemberResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserService currentUserService;
    private readonly IWorkspaceAccessService workspaceAccessService;
    private readonly IMapper mapper;
    
    public AddWorkspaceMemberCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService,
        IWorkspaceAccessService workspaceAccessService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.currentUserService = currentUserService;
        this.workspaceAccessService = workspaceAccessService;
        this.mapper = mapper;
    }
    
    public async Task<ApiResponse<WorkspaceMemberResponse>> Handle(AddWorkspaceMemberCommand request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<WorkspaceMemberResponse>("Kullanıcı bilgisi bulunamadı.");

        var membership = await workspaceAccessService.GetActiveMembershipAsync(request.WorkspaceId, userId);
        if (membership == null)
            return new ApiResponse<WorkspaceMemberResponse>("Workspace bulunamadı.");

        if (membership.Role != WorkspaceRole.Owner)
            return new ApiResponse<WorkspaceMemberResponse>("Bu işlem için yetkiniz yok.");

        var email = request.Request.Email.Trim().ToLowerInvariant();
        var users = await unitOfWork.UserRepository.GetAllAsync(x => x.Email == email && x.IsActive);
        var user = users.FirstOrDefault();
        if (user == null)
            return new ApiResponse<WorkspaceMemberResponse>("Bu e-posta adresiyle kayıtlı bir kullanıcı bulunamadı.");

        var existing = (await unitOfWork.WorkspaceMemberRepository.GetAllAsync(
            x => x.WorkspaceId == request.WorkspaceId && x.UserId == user.Id)).FirstOrDefault();

        WorkspaceMember member;
        if (existing == null)
        {
            member = new WorkspaceMember
            {
                WorkspaceId = request.WorkspaceId,
                UserId = user.Id,
                User = user,
                Role = WorkspaceRole.Member
            };
            await unitOfWork.WorkspaceMemberRepository.AddAsync(member);
        }
        else if (existing.IsActive)
        {
            return new ApiResponse<WorkspaceMemberResponse>("Bu kullanıcı zaten workspace üyesi.");
        }
        else
        {
            existing.Reactivate();
            existing.User = user;
            member = existing;
        }

        await unitOfWork.Complete(cancellationToken);

        return new ApiResponse<WorkspaceMemberResponse>(mapper.Map<WorkspaceMemberResponse>(member));
    }
}