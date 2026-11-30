using Linkra.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linkra.Infrastructure.Persistence.Configurations;

public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).UseIdentityByDefaultColumn();

        builder.Property(x => x.InsertedUser).IsRequired().HasMaxLength(100);
        builder.Property(x => x.InsertedDate).IsRequired();
        builder.Property(x => x.UpdatedUser).HasMaxLength(100);
        builder.Property(x => x.UpdatedDate);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
    }
}

    
