using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.Models.Responses;
using MediatR;

namespace Linkra.Application.Features.Projects.GetProjectById;

public record GetProjectByIdQuery(Guid ProjectId) : IRequest<ApiResponse<ProjectDetailResponse>>;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ApiResponse<ProjectDetailResponse>>
{
    private readonly ICurrentUserService currentUserService;
    private readonly IProjectAccessService projectAccessService;
    private readonly IMapper mapper;

    public GetProjectByIdQueryHandler(ICurrentUserService currentUserService,
        IProjectAccessService projectAccessService, IMapper mapper)
    {
        this.currentUserService = currentUserService;
        this.projectAccessService = projectAccessService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<ProjectDetailResponse>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        if (currentUserService.UserId is not Guid userId)
            return new ApiResponse<ProjectDetailResponse>("Kullanıcı bilgisi bulunamadı.");

        var access = await projectAccessService.GetAccessAsync(request.ProjectId, userId);
        if (access == null)
            return new ApiResponse<ProjectDetailResponse>("Proje bulunamadı.");

        return new ApiResponse<ProjectDetailResponse>(mapper.Map<ProjectDetailResponse>(access));
    }
}