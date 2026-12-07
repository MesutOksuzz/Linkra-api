using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models.Requests;
using Linkra.Application.Features.Workspaces.AddWorkspaceMember;
using Linkra.Application.Features.Workspaces.CreateWorkspace;
using Linkra.Application.Features.Workspaces.GetMyWorkspaces;
using Linkra.Application.Features.Workspaces.GetWorkspaceById;
using Linkra.Application.Features.Workspaces.GetWorkspaceMembers;
using Linkra.Application.Features.Workspaces.Models.Requests;
using Linkra.Application.Features.Workspaces.Models.Responses;
using Linkra.Application.Features.Workspaces.RemoveWorkspaceMember;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Linkra.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkspacesController : ControllerBase
{
    private readonly IMediator mediator;

    public WorkspacesController(IMediator mediator)
    {
        this.mediator = mediator;
    }
    
    [HttpPost]
    public async Task<ActionResult<ApiResponse<WorkspaceResponse>>> Create([FromBody] CreateWorkspaceRequest request)
    {
        var result = await mediator.Send(new CreateWorkspaceCommand(request));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<WorkspaceResponse>>>> GetMine()
    {
        var result = await mediator.Send(new GetMyWorkspacesQuery());
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [HttpGet("{workspaceId:guid}")]
    public async Task<ActionResult<ApiResponse<WorkspaceDetailResponse>>> GetById([FromRoute] Guid workspaceId)
    {
        var result = await mediator.Send(new GetWorkspaceByIdQuery(workspaceId));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{workspaceId:guid}/members")]
    public async Task<ActionResult<ApiResponse<List<WorkspaceMemberResponse>>>> GetMembers([FromRoute] Guid workspaceId)
    {
        var result = await mediator.Send(new GetWorkspaceMembersQuery(workspaceId));
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [HttpPost("{workspaceId:guid}/members")]
    public async Task<ActionResult<ApiResponse<WorkspaceMemberResponse>>> AddMember([FromRoute] Guid workspaceId,
        [FromBody] AddWorkspaceMemberRequest request)
    {
        var result = await mediator.Send(new AddWorkspaceMemberCommand(workspaceId, request));
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [HttpDelete("{workspaceId:guid}/members/{userId:guid}")]
    public async Task<ActionResult<ApiResponse>> RemoveMember([FromRoute] Guid workspaceId, [FromRoute] Guid userId)
    {
        var result = await mediator.Send(new RemoveWorkspaceMemberCommand(workspaceId, userId));
        return result.Success ? Ok(result) : BadRequest(result);
    }
}