using Linkra.Domain.Common;

namespace Linkra.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public long UserId { get; set;}
    //[ForeignKey(nameof(UserId))]
    public User User { get; set;} = null!;

    public string TokenHash { get; set;} = string.Empty;
    public DateTime ExpiresAt { get; set;}  //bitiş tarihi gibi
    public DateTime? RevokedAt { get; set;} // geri çekilme
    
    public bool IsUsable(DateTime now) => RevokedAt == null && ExpiresAt > now;

    public void Revoke(DateTime now)
    {
        RevokedAt ??= now;
    }
}