using Linkra.Domain.Projects;
using Linkra.Domain.Users;
using Linkra.Domain.Workspaces;

namespace Linkra.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<User> UserRepository { get; }
    IGenericRepository<RefreshToken> RefreshTokenRepository { get; }
    IGenericRepository<Workspace> WorkspaceRepository { get; }
    IGenericRepository<WorkspaceMember> WorkspaceMemberRepository { get; }
    IGenericRepository<Project> ProjectRepository { get; }

    Task Complete(CancellationToken cancellationToken = default);
}
//yeni entity'ler geldikçe (workspace,project...) buraya birer satır eklenecek.