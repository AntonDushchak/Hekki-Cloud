using HekkiCloud.Application.Access;
using HekkiCloud.Application.Clubs;
using HekkiCloud.Infrastructure.Access;
using HekkiCloud.Infrastructure.Clubs;
using HekkiCloud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HekkiCloud.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionName = "HekkiCloud";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString(ConnectionName);
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException($"Connection string '{ConnectionName}' is not set, see README.md");

        services.AddScoped<AccessInterceptor>();
        services.AddScoped<IApiKeyLookup, ApiKeyLookup>();
        services.AddScoped<IClubQueries, ClubQueries>();

        services.AddDbContext<HekkiCloudDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<AccessInterceptor>();

            options.UseNpgsql(connection)
                .AddInterceptors(interceptor);
        });
        services.AddHealthChecks().AddDbContextCheck<HekkiCloudDbContext>("database");
        return services;
    }
}
