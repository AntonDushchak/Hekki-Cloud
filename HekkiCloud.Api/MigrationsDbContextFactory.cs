using HekkiCloud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HekkiCloud.Api
{
    public class MigrationsDbContextFactory : IDesignTimeDbContextFactory<HekkiCloudDbContext>
    {
        public HekkiCloudDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .AddEnvironmentVariables()
                .Build();

            var connection = configuration.GetConnectionString("HekkiCloudOwner")
                ?? throw new InvalidOperationException("Connection string 'HekkiCloudOwner' is not set, see README.md");

            var options = new DbContextOptionsBuilder<HekkiCloudDbContext>()
                .UseNpgsql(connection)
                .Options;

            return new HekkiCloudDbContext(options);
        }
    }
}
