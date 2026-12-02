using HekkiCloud.Domain.Clubs;
using Microsoft.EntityFrameworkCore;

namespace HekkiCloud.Infrastructure.Persistence;

public class HekkiCloudDbContext(DbContextOptions<HekkiCloudDbContext> options) : DbContext(options)
{
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Track> Tracks => Set<Track>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseSnakeCaseNamingConvention();
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HekkiCloudDbContext).Assembly);
}
