using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models;
using Linkra.Application.Features.Auth.Models.Requests.Users;
using Linkra.Application.Features.Auth.Models.Responses.Users;
using Linkra.Domain.Users;
using MediatR;

namespace Linkra.Application.Features.Auth.Refresh;

public record RefreshTokenCommand(RefreshTokenRequest Request) : IRequest<ApiResponse<AuthResponse>>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ApiResponse<AuthResponse>>
{
    private const string InvalidToken = "Oturumun süresi doldu, lütfen tekrar giriş yapın.";

    private readonly IUnitOfWork unitOfWork;
    private readonly ITokenService tokenService;
    private readonly IMapper mapper;

    public RefreshTokenCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.tokenService = tokenService;
        this.mapper = mapper;
    }

    public async Task<ApiResponse<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var tokenHash = tokenService.HashRefreshToken(request.Request.RefreshToken);

        var tokens = await unitOfWork.RefreshTokenRepository.GetAllAsync(x => x.TokenHash == tokenHash, "User");
        var storedToken = tokens.FirstOrDefault();

        if (storedToken == null || !storedToken.IsUsable(now) || !storedToken.User.IsActive)
            return new ApiResponse<AuthResponse>(InvalidToken);

        storedToken.Revoke(now);

        var user = storedToken.User;
        var accessToken = tokenService.CreateAccessToken(user);
        var newRefreshToken = tokenService.CreateRefreshToken();

        await unitOfWork.RefreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshToken.TokenHash,
            ExpiresAt = newRefreshToken.ExpiresAt
        });

        await unitOfWork.Complete(cancellationToken);

        var response = new AuthResponse
        {
            AccessToken = accessToken.Token,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshToken = newRefreshToken.Token,
            RefreshTokenExpiresAt = newRefreshToken.ExpiresAt,
            User = mapper.Map<UserResponse>(user)
        };

        return new ApiResponse<AuthResponse>(response);
    }
}