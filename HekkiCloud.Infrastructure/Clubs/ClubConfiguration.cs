using HekkiCloud.Domain.Clubs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HekkiCloud.Infrastructure.Clubs
{
    public class ClubConfiguration : IEntityTypeConfiguration<Club>
    {
        public void Configure(EntityTypeBuilder<Club> builder)
        {
            builder.ToTable("clubs");
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Name).HasMaxLength(100);
            builder.Property(x => x.City).HasMaxLength(100);
        }
    }
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("groups");
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Name).HasMaxLength(100);
            builder.Property(x => x.SharedClients).HasDefaultValue(false);
            builder.Property(x => x.SharedRacers).HasDefaultValue(false);
            builder.HasMany(x => x.Clubs)
                .WithOne()
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class GroupClubConfiguration : IEntityTypeConfiguration<GroupClub>
    {
        public void Configure(EntityTypeBuilder<GroupClub> builder)
        {
            builder.ToTable("group_clubs");
            builder.HasKey(x => new { x.GroupId, x.ClubId });
            builder.HasOne<Club>()
                .WithMany()
                .HasForeignKey(x => x.ClubId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
