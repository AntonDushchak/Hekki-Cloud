using HekkiCloud.Domain.Access;
using HekkiCloud.Domain.Clubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HekkiCloud.Infrastructure.Access
{
    public class ClubStaffConfiguration : IEntityTypeConfiguration<ClubStaff>
    {
        public void Configure(EntityTypeBuilder<ClubStaff> builder)
        {
            builder.ToTable("club_staff");
            builder.HasKey(x => new { x.AccountId, x.ClubId });
            builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(50);
            builder.HasOne<Account>()
                .WithMany()
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(x => x.ClubId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
