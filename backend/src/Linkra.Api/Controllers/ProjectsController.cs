using AutoMapper;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.CreateProject;
using Linkra.Application.Features.Projects.GetWorkspaceProjects;
using Linkra.Application.Features.Projects.Models.Requests;
using Linkra.Application.Features.Projects.Models.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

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
        [FromRoute] CreateProjectRequest request)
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
}