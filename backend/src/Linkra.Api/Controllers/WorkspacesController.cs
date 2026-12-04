using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models.Requests.Workspaces;
using Linkra.Application.Features.Auth.Models.Responses.Workspaces;
using Linkra.Application.Features.Workspaces;
using Linkra.Application.Features.Workspaces.CreateWorkspace;
using Linkra.Application.Features.Workspaces.GetMyWorkspaces;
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
}