namespace Linkra.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set;}
    public string InsertedUser { get; set;} = string.Empty;
    public DateTime InsertedDate { get; set;}
    public string? UpdatedUser { get; set;}
    public DateTime? UpdatedDate { get; set;}
    public bool IsActive { get; set; } = true;

}