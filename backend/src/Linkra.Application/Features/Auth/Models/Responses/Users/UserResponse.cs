namespace Linkra.Application.Features.Auth.Models.Responses.Users;

public class UserResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime InsertedDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
}