using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth;
using Linkra.Application.Features.Auth.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Linkra.Application.Features.Auth.Login;

namespace Linkra.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator mediator;

    public AuthController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Register([FromBody] RegisterRequest request)
    {
        var result = await mediator.Send(new RegisterCommand(request));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
    {
        var result = await mediator.Send(new LoginCommand(request));
        return result.Success ? Ok(result) : BadRequest(result);
    }
}