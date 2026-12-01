using Linkra.Application.Common.Models;
using Linkra.Domain.Entities;
using MediatR;

namespace Linkra.Application.Features.Auth.GetCurrentUser;

    public record GetCurrentUserQuery : IRequest<ApiResponse<UserResponse>>;
