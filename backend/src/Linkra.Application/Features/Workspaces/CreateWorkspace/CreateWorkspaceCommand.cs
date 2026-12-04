using Linkra.Application.Common.Models;
using MediatR;

namespace Linkra.Application.Features.Workspaces.CreateWorkspace;

public record CreateWorkspaceCommand(CreateWorkspaceRequest Request) : IRequest<ApiResponse<WorkspaceResponse>>;