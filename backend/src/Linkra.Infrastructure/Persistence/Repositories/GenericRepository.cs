using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Linkra.Application.Common.Interfaces;
using Linkra.Domain.Common;

namespace Linkra.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    private readonly LinkraDbContext dbContext;

    public GenericRepository(LinkraDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<TEntity?> GetByIdAsync(long id, params string[] includes)
    {
        var query = ApplyIncludes(dbContext.Set<TEntity>().AsQueryable(), includes);
        return await query.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<TEntity>> GetAllAsync(params string[] includes)
    {
        var query = ApplyIncludes(dbContext.Set<TEntity>().AsQueryable(), includes);
        return await query.ToListAsync();
    }

    public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate, params string[] includes)
    {
        var query = ApplyIncludes(dbContext.Set<TEntity>().Where(predicate), includes);
        return await query.ToListAsync();
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await dbContext.Set<TEntity>().AnyAsync(predicate);
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await dbContext.Set<TEntity>().AddAsync(entity);
        return entity;
    }

    public void Update(TEntity entity)
    {
        dbContext.Set<TEntity>().Update(entity);
    }

    public void Delete(TEntity entity)
    {
        dbContext.Set<TEntity>().Remove(entity);
    }

    private static IQueryable<TEntity> ApplyIncludes(IQueryable<TEntity> query, string[] includes)
    {
        return includes.Aggregate(query, (current, include) => current.Include(include));
    }
}