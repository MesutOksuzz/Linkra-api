using Linkra.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Linkra.Domain.Users;
using Linkra.Application.Common.Interfaces;
using Linkra.Domain.Projects;
using Linkra.Domain.Workspaces;

namespace Linkra.Infrastructure.Persistence;

public class LinkraDbContext : DbContext
{
    private readonly ICurrentUserService currentUserService;
    public LinkraDbContext(DbContextOptions<LinkraDbContext> options, ICurrentUserService currentUserService) : base(options)
    {
        this.currentUserService = currentUserService;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LinkraDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
    
    //Her entity'nin ortak audit alanlarını (InsertedDate, InsertedUser, UpdatedDate, UpdatedUser, IsActive) her handler'da tek tek doldurmayalım diye
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {  //fluentapi
        var now = DateTime.UtcNow;
        var currentUser = currentUserService.Email ?? "anonymous"; 

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.InsertedDate = now;
                    entry.Entity.InsertedUser = currentUser;
                    entry.Entity.IsActive = true;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedDate = now;
                    entry.Entity.UpdatedUser = currentUser;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsActive = false;
                    entry.Entity.UpdatedDate = now;
                    entry.Entity.UpdatedUser = currentUser;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
    
}