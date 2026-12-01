using Linkra.Domain.Common;

namespace Linkra.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public long UserId { get; set;}
    public User User { get; set;} = null!;

    public string TokenHash { get; set;} = string.Empty;
    public DateTime ExpiresAt { get; set;}
    public DateTime? RevokedAt { get; set;}
    
    public bool IsUsable(DateTime now) => RevokedAt == null && ExpiresAt > now;

    public void Revoke(DateTime now)
    {
        RevokedAt ??= now;
    }
}