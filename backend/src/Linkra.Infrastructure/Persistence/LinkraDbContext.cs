using Linkra.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Linkra.Domain.Entities;

namespace Linkra.Infrastructure.Persistence;

public class LinkraDbContext : DbContext
{
    public LinkraDbContext(DbContextOptions<LinkraDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LinkraDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        const string currentUser = "anonymous"; // JWT adımında giriş yapan kullanıcıyla değişecek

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