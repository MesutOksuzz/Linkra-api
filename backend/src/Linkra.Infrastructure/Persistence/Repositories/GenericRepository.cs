using System.Linq.Expressions;  // Expression<Func<...>> tipi için (predicate'ler)
using Microsoft.EntityFrameworkCore;  // FirstOrDefaultAsync, ToListAsync, AnyAsync, Include burada
using Linkra.Application.Common.Interfaces; // uyguladığımız arayüz (IGenericRepository) burada
using Linkra.Domain.Common; // BaseEntity (where kısıtı için)

namespace Linkra.Infrastructure.Persistence.Repositories;

//yalnızca BaseEntity sınıfından türemiş nesneler(TEntity) ile çalışabilen ,
//genel erişimli ve IGenericRepository<TEntity> arayüzünün kurallarını uygulayan GenericRepository adında bir sınıf tanımla.
public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity   
{ 
    // readonly: sadece constructor'da atanabilir, sonra değiştirilemez.
    // Tüm metotlar bu DbContext üzerinden çalışır. DI'dan gelir (Scoped → istek başına bir tane).
    private readonly LinkraDbContext dbContext;
    
// Constructor. UnitOfWork, "new GenericRepository<User>(dbContext)" diyerek kendi DbContext'ini verir.
// Böylece aynı istekteki TÜM repository'ler AYNI DbContext'i paylaşır → tek Complete() hepsini kaydeder.
    public GenericRepository(LinkraDbContext dbContext)
    {
        this.dbContext = dbContext;  // this.dbContext = alan, dbContext = parametre (adları aynı)
    }
    
    // async Task<TEntity?>: asenkron çalışır, sonunda bir TEntity YA DA null döner (? = null olabilir).
    // params string[] includes: istersen ilişkili tabloları virgülle verebilirsin:
    //      GetByIdAsync(5)                    → sadece kayıt
    //      GetByIdAsync(5, "User")            → kayıt + User'ı (navigation property) da yükle
    //      GetByIdAsync(5, "A", "A.B")        → birden fazla Include
    public async Task<TEntity?> GetByIdAsync(long id, params string[] includes)
    {
        // dbContext.Set<TEntity>() → bu entity'nin tablosu (TEntity = User ise "Users" tablosu). DbSet<TEntity> döner.
        // .AsQueryable()          → IQueryable'a çevirir. HENÜZ SQL ÇALIŞMADI, sadece sorgu "tarif ediliyor".
        // ApplyIncludes(...)      → varsa Include'ları sorguya ekler (aşağıda açıklandı)
        var query = ApplyIncludes(dbContext.Set<TEntity>().AsQueryable(), includes);
        
        // FirstOrDefaultAsync(şart) → şarta uyan İLK kaydı getirir, yoksa null (default) döner.
        // SQL BURADA çalışır:  SELECT ... FROM "Users" WHERE "Id" = @id LIMIT 1
        // x => x.Id == id   → lambda: "her x için, x.Id id'ye eşit mi?". x.Id'ye "where TEntity : BaseEntity" sayesinde erişebiliyoruz.
        // NOT: FindAsync kullanmıyoruz, çünkü FindAsync Include'ları yok sayar (OTS dersi)
        return await query.FirstOrDefaultAsync(x => x.Id == id);
    }
    
    // Aynı isimde iki metot = OVERLOAD. Parametrelerine göre hangisinin çağrılacağına derleyici karar verir.
    // Bu sürüm şartsız: tablodaki TÜM kayıtlar.
    public async Task<List<TEntity>> GetAllAsync(params string[] includes)
    {
        var query = ApplyIncludes(dbContext.Set<TEntity>().AsQueryable(), includes);
        // ToListAsync() → sorguyu ÇALIŞTIRIR ve sonucu List<TEntity> olarak verir.
        // SQL:  SELECT ... FROM "Users"
        return await query.ToListAsync();
    }
    
    // Expression<Func<TEntity, bool>> predicate:
    //   Func<TEntity, bool>   = "TEntity alıp bool döndüren fonksiyon" (bir şart).
    //   Expression<...>       = bu fonksiyonu ÇALIŞTIRMA, KODUNU (ağacını) EF'ye ver → EF onu SQL'e çevirir.
    //   Çağıran taraf:  GetAllAsync(x => x.Email == email && x.IsActive)
    public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>> predicate, params string[] includes)
    {   
        // .Where(predicate) → filtre ekler (HENÜZ çalışmadı). Where zaten IQueryable döndüğü için AsQueryable gerekmedi.
        var query = ApplyIncludes(dbContext.Set<TEntity>().Where(predicate), includes);
        // SQL:  SELECT ... FROM "Users" WHERE "Email" = @p0 AND "IsActive"
        // Filtre VERİTABANINDA uygulanır, sadece eşleşen satırlar belleğe gelir.
        return await query.ToListAsync();
    }
    
    // Kayıt GETİRMEZ, sadece "şarta uyan en az bir kayıt var mı?" diye sorar → true/false.
    // RegisterCommandHandler'da: AnyAsync(x => x.Email == email) → "bu e-posta kayıtlı mı?"
    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
    {
        // SQL:  SELECT EXISTS (SELECT 1 FROM "Users" WHERE "Email" = @p0)
        // GetAllAsync(...).Count > 0 yazsaydık tüm satırlar belleğe çekilirdi. AnyAsync çok daha hafif.
        return await dbContext.Set<TEntity>().AnyAsync(predicate);
    }

    // Entity'yi ChangeTracker'a "Added" (eklenecek) olarak işaretler. DB'ye YAZMAZ.
    // Yazma işi UnitOfWork.Complete() → SaveChangesAsync() ile olur (INSERT orada çalışır)
    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await dbContext.Set<TEntity>().AddAsync(entity);
        // Aynı nesneyi geri döner. Complete()'ten SONRA entity.Id dolu olur (DB identity'yi üretir).
        return entity;
    }
    
    // Entity'yi ve navigation property'lerini "Modified" olarak işaretler. DB'ye YAZMAZ.
    // async değil: sadece bellekteki işarete dokunuyor, beklenecek bir I/O (DB/ağ) yok.
    // NOT (FR-002b dersi): DB'den OKUNMUŞ (takip edilen) bir entity için gerekmez. EF değişikliği zaten fark eder.
    //   Update, Include ile gelen ilişkileri de "değişti" sayar → gereksiz UPDATE çalışabilir.
    public void Update(TEntity entity)
    {
        dbContext.Set<TEntity>().Update(entity);
    }
    
    // Entity'yi "Deleted" olarak işaretler. DB'ye YAZMAZ.
    // Complete() → LinkraDbContext.SaveChangesAsync override'ı bunu yakalar:
    //   Deleted → Modified'a çevirir, IsActive = false yapar → SOFT DELETE (satır silinmez, pasif olur).
    public void Delete(TEntity entity)
    {
        dbContext.Set<TEntity>().Remove(entity);
    }
    
    // private: sadece bu sınıf içinden çağrılabilir.
    // static: sınıfın alanlarını (dbContext) kullanmıyor, sadece parametreleriyle çalışıyor.
    // IQueryable alır, IQueryable döner → hâlâ SQL ÇALIŞMADI, sadece sorgu büyüdü.
    private static IQueryable<TEntity> ApplyIncludes(IQueryable<TEntity> query, string[] includes)
    {
        //Aggregate(başlangıç, (birikmiş, sıradaki) => yeniBirikmiş)
        //     Listedeki her eleman için fonksiyonu çalıştırır, sonucu bir sonrakine aktarır.
        //includes = ["User", "Project"] ise şuna eşittir:
        //     query.Include("User").Include("Project")
        //    includes boşsa → query olduğu gibi döner (Include eklenmez).
        //Include("User") → SQL'e JOIN ekler, navigation property'yi (storedToken.User) doldurur.
        //Unutulursa hata VERMEZ, property sessizce null kalır (profilindeki not).
        return includes.Aggregate(query, (current, include) => current.Include(include));
    }
}