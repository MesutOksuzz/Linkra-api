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
    
    
}