namespace Linkra.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get;}
    string? Email { get;}
}

//iki alanda nullable çünkü tokensız isteklerde(register,login) giriş yapmış kimse yok