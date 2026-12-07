using System.Linq.Expressions;  // Expression<Func<...>> tipi için (predicate'ler)
using Microsoft.EntityFrameworkCore;  // FirstOrDefaultAsync, ToListAsync, AnyAsync, Include burada
using Linkra.Application.Common.Interfaces; // uyguladığımız arayüz (IGenericRepository) burada
using Linkra.Domain.Common; // BaseEntity (where kısıtı için)

namespace Linkra.Infrastructure.Persistence.Repositories;

//yalnızca BaseEntity sınıfından türemiş nesneler(TEntity) ile çalışabilen ,
//genel erişimli ve IGenericRepository<TEntity> arayüzünün kurallarını uygulayan GenericRepository adında bir sınıf tanımla.
public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity   
{ 
    private readonly LinkraDbContext dbContext;

    public GenericRepository(LinkraDbContext dbContext)
    {
        this.dbContext = dbContext;  
    }
    
    public async Task<TEntity?> GetByIdAsync(Guid id, params string[] includes)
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