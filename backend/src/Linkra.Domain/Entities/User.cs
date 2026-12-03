using Linkra.Domain.Common;

namespace Linkra.Domain.Entities;

public class User : BaseEntity
{
    //[Required, MaxLenght(100)]
    public string Email { get; set; } = string.Empty;
    
    //[Required]
    //[MaxLenght(250)]
    public string PasswordHash { get; set;} = string.Empty;
    public string FirstName { get; set;} = string.Empty;
    public string LastName { get; set;} = string.Empty;
    public DateTime? LastLoginDate { get; set;}
}