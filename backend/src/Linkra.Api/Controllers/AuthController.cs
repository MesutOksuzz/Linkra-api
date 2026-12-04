using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth;
using Linkra.Application.Features.Auth.Register;
using MediatR;
using Linkra.Application.Features.Auth.Refresh;
using Microsoft.AspNetCore.Mvc;
using Linkra.Application.Features.Auth.Login;
using Linkra.Application.Features.Auth.GetCurrentUser;
using Microsoft.AspNetCore.Authorization;
using Linkra.Application.Features.Auth.Logout;
using Linkra.Application.Features.Auth.Models;
using Linkra.Application.Features.Auth.Models.Requests.Users;
using Linkra.Application.Features.Auth.Models.Responses.Users;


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
    
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Register([FromBody] RegisterRequest request)
    {
        var result = await mediator.Send(new RegisterCommand(request));
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login([FromBody] LoginRequest request)
    {
        var result = await mediator.Send(new LoginCommand(request));
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Refresh([FromBody] RefreshTokenRequest request)
    {
        var result = await mediator.Send(new RefreshTokenCommand(request));
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse>> Logout([FromBody] RefreshTokenRequest request)
    {
        var result = await mediator.Send(new LogoutCommand(request));
        return Ok(result);
    }
    
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Me()
    {
        var result = await mediator.Send(new GetCurrentUserQuery());
        return result.Success ? Ok(result) : BadRequest(result);
    }
}