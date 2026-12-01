using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Linkra.Application.Common.Interfaces;
using Linkra.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Linkra.Infrastructure.Security;

public class TokenService : ITokenService
{
    private readonly JwtSettings jwtSettings;

    public TokenService(JwtSettings jwtSettings)
    {
        this.jwtSettings = jwtSettings;
    }

    public AccessTokenResult CreateAccessToken(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(jwtSettings.AccessTokenExpirationMinutes);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );
        return new AccessTokenResult(new
            JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}