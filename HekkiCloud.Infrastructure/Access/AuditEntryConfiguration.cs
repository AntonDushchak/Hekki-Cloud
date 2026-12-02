using HekkiCloud.Domain.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HekkiCloud.Infrastructure.Access
{
    public class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
    {
        public void Configure(EntityTypeBuilder<AuditEntry> builder)
        {
            builder.ToTable("audit_log");
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Action).HasMaxLength(100);
            builder.Property(x => x.EntityType).HasMaxLength(100);
            builder.Property(x => x.Details).IsRequired().HasColumnType("jsonb");
            builder.HasIndex(x => new { x.ClubId, x.OccurredAt });
        }
    }

}
