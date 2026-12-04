using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models;
using Linkra.Application.Features.Auth.Models.Requests.Users;
using Linkra.Application.Features.Auth.Models.Responses.Users;
using Linkra.Domain.Users;
using MediatR;

namespace Linkra.Application.Features.Auth.Login;

public record LoginCommand(LoginRequest Request) : IRequest<ApiResponse<AuthResponse>>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, ApiResponse<AuthResponse>>
{
    private const string InvalidCredentials = "E-posta veya şifre hatalı.";

    private readonly IUnitOfWork unitOfWork;
    private readonly IPasswordHasher passwordHasher;
    private readonly ITokenService tokenService;
    private readonly IMapper mapper;

    public LoginCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, ITokenService tokenService,
        IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.passwordHasher = passwordHasher;
        this.tokenService = tokenService;
        this.mapper = mapper;
    }
    
    public async Task<ApiResponse<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Request.Email.Trim().ToLowerInvariant();

        var users = await unitOfWork.UserRepository.GetAllAsync(x => x.Email == email && x.IsActive);
        var user = users.FirstOrDefault();

        if (user == null || !passwordHasher.Verify(request.Request.Password, user.PasswordHash))
            return new ApiResponse<AuthResponse>(InvalidCredentials);

        user.LastLoginDate = DateTime.UtcNow;
        unitOfWork.UserRepository.Update(user);
        
        var accessToken = tokenService.CreateAccessToken(user);
        var refreshToken = tokenService.CreateRefreshToken();

        await unitOfWork.RefreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshToken.TokenHash,
            ExpiresAt = refreshToken.ExpiresAt
        });

        await unitOfWork.Complete(cancellationToken);

        var response = new AuthResponse
        {
            AccessToken = accessToken.Token,
            AccessTokenExpiresAt = accessToken.ExpiresAt,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiresAt = refreshToken.ExpiresAt,
            User = mapper.Map<UserResponse>(user)
        };

        return new ApiResponse<AuthResponse>(response);
    }
}

