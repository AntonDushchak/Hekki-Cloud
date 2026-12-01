using Microsoft.EntityFrameworkCore;

namespace HekkiCloud.Infrastructure.Persistence;

public class HekkiCloudDbContext(DbContextOptions<HekkiCloudDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HekkiCloudDbContext).Assembly);
}
