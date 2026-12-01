using Linkra.Domain.Entities;

namespace Linkra.Application.Common.Interfaces;

public interface ITokenService
{
    AccessTokenResult CreateAccessToken(User user);
}
public record AccessTokenResult (string Token, DateTime ExpiresAt);