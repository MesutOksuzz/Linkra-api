using Linkra.Application.Common.Models;
using MediatR;

namespace Linkra.Application.Features.Auth.Login;

public record LoginCommand(LoginRequest Request) : IRequest<ApiResponse<AuthResponse>>;