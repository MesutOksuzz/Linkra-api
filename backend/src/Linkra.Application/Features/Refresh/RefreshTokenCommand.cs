using Linkra.Application.Common.Models;
using MediatR;

namespace Linkra.Application.Features.Auth.Refresh;

public record RefreshTokenCommand(RefreshTokenRequest Request) : IRequest<ApiResponse<AuthResponse>>;