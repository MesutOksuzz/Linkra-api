namespace Linkra.Application.Features.Auth.Models.Requests.Users;

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}