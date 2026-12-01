namespace Linkra.Application.Common.Interfaces;

public interface ICurrentUserService
{
    long? UserId { get;}
    string? Email { get;}
}

//iki alanda nullable çünkü tokensız isteklerde(register,login) giriş yapmış kimse yok