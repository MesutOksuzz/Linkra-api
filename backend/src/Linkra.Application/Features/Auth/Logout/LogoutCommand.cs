using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models.Requests.Users;
using MediatR;

namespace Linkra.Application.Features.Auth.Logout;

public record LogoutCommand(RefreshTokenRequest Request) : IRequest<ApiResponse>;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ApiResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly ITokenService tokenService;

    public LogoutCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        this.unitOfWork = unitOfWork;
        this.tokenService = tokenService;
    }

    public async Task<ApiResponse> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.HashRefreshToken(request.Request.RefreshToken);

        var tokens = await unitOfWork.RefreshTokenRepository.GetAllAsync(x => x.TokenHash == tokenHash);
        var storedToken = tokens.FirstOrDefault();

        if (storedToken != null && storedToken.RevokedAt == null)
        {
            storedToken.Revoke(DateTime.UtcNow);
            await unitOfWork.Complete(cancellationToken);
        }

        return new ApiResponse();
    }
}