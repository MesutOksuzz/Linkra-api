namespace Linkra.Application.Features.Auth.Models.Requests;

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}