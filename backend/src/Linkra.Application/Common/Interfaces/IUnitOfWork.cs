using Linkra.Domain.Entities;

namespace Linkra.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<User> UserRepository { get; }
    IGenericRepository<RefreshToken> RefreshTokenRepository { get; }

    Task Complete(CancellationToken cancellationToken = default);
}
//yeni entity'ler geldikçe (workspace,project...) buraya birer satır eklenecek.