using Linkra.Application.Common.Models;
using MediatR;

namespace Linkra.Application.Features.Workspaces.GetMyWorkspaces;

public record GetMyWorkspacesQuery : IRequest<ApiResponse<List<WorkspaceResponse>>>;

    
