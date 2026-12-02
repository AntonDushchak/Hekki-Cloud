using HekkiCloud.Domain.Access;
using HekkiCloud.Domain.Clubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HekkiCloud.Infrastructure.Access
{
    public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
    {
        public void Configure(EntityTypeBuilder<ApiKey> builder)
        {
            builder.ToTable("api_keys");
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Hash).HasMaxLength(64);
            builder.Property(x => x.Name).HasMaxLength(100);
            builder.Property(x => x.Prefix).HasMaxLength(16);
            builder.HasIndex(x => x.Hash).IsUnique();
            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(x => x.ClubId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
