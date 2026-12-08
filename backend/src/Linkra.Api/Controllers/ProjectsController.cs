using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.CreateProject;
using Linkra.Application.Features.Projects.GetWorkspaceProjects;
using Linkra.Application.Features.Projects.Models.Requests;
using Linkra.Application.Features.Projects.Models.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Linkra.Application.Features.Projects.GetProjectById;
using Linkra.Application.Features.Projects.UpdateProject;

namespace Linkra.Api.Controllers;

[ApiController]
[Route("api")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator mediator;

    public ProjectsController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost("Workspaces/{workspaceId:guid}/projects")]
    public async Task<ActionResult<ApiResponse<ProjectResponse>>> Create([FromRoute] Guid workspaceId,
        [FromBody] CreateProjectRequest request)
    {
        var result = await mediator.Send(new CreateProjectCommand(workspaceId, request));
        return result.Success ? Ok(result) : BadRequest(result);
    }
    [HttpGet("Workspaces/{workspaceId:guid}/projects")]
    public async Task<ActionResult<ApiResponse<List<ProjectResponse>>>> GetByWorkspace([FromRoute] Guid workspaceId)
    {
        var result = await mediator.Send(new GetWorkspaceProjectsQuery(workspaceId));
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [HttpGet("Projects/{projectId:guid}")]
    public async Task<ActionResult<ApiResponse<ProjectDetailResponse>>> GetById([FromRoute] Guid projectId)
    {
        var result = await mediator.Send(new GetProjectByIdQuery(projectId));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("Projects/{projectId:guid}")]
    public async Task<ActionResult<ApiResponse<ProjectDetailResponse>>> Update([FromRoute] Guid projectId,
        [FromBody] UpdateProjectRequest request)
    {
        var result = await mediator.Send(new UpdateProjectCommand(projectId, request));
        return result.Success ? Ok(result) : BadRequest(result);
    }
}