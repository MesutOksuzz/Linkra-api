using Linkra.Domain.Entities;

namespace Linkra.Application.Common.Interfaces;

public interface ITokenService
{
    AccessTokenResult CreateAccessToken(User user);
    RefreshTokenResult CreateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
public record AccessTokenResult (string Token, DateTime ExpiresAt);
public record RefreshTokenResult(string Token, string TokenHash, DateTime ExpiresAt);