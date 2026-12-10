using Linkra.Application.Common.Interfaces;
using Linkra.Domain.Projects;
using Linkra.Domain.Users;
using Linkra.Domain.Workspaces;
using Linkra.Infrastructure.Persistence.Repositories;

namespace Linkra.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly LinkraDbContext dbContext;
    private IGenericRepository<RefreshToken>? refreshTokenRepository;
    private IGenericRepository<User>? userRepository;
    private IGenericRepository<Workspace>? workspaceRepository;
    private IGenericRepository<WorkspaceMember>? workspaceMemberRepository;
    private IGenericRepository<Project>? projectRepository;

    public UnitOfWork(LinkraDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public IGenericRepository<User> UserRepository => userRepository ??= new GenericRepository<User>(dbContext);
    public IGenericRepository<RefreshToken> RefreshTokenRepository => refreshTokenRepository ??= new GenericRepository<RefreshToken>(dbContext);
    
    public IGenericRepository<Workspace> WorkspaceRepository =>
        workspaceRepository ??= new GenericRepository<Workspace>(dbContext);
    public IGenericRepository<WorkspaceMember> WorkspaceMemberRepository =>
        workspaceMemberRepository ??= new GenericRepository<WorkspaceMember>(dbContext);

    public IGenericRepository<Project> ProjectRepository =>
        projectRepository ??= new GenericRepository<Project>(dbContext);
    //??= şu demek: "alan boşsa oluştur ve ata, doluysa var olanı döndür."

    public async Task Complete(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}