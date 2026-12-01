using Linkra.Application.Common.Models;
using MediatR;

namespace Linkra.Application.Features.Auth.Logout;

public record LogoutCommand(RefreshTokenRequest Request) : IRequest<ApiResponse>;