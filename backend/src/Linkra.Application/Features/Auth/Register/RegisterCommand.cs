using Linkra.Application.Common.Models;
using MediatR;

namespace Linkra.Application.Features.Auth.Register;

public record RegisterCommand(RegisterRequest Request) : IRequest<ApiResponse<UserResponse>>;
