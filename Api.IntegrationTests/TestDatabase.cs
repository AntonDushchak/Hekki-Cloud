using HekkiCloud.Application.Access;
using HekkiCloud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Api.IntegrationTests;

/// <summary>
/// The test database. Tests wipe it, so it must not be the database you work with.
/// Connection strings come from the API's user secrets or from environment variables.
/// </summary>
public static class TestDatabase
{
    public const string ApiKey = "HEKKI_CLOUD_TEST_DB";
    public const string OwnerKey = "HEKKI_CLOUD_TEST_DB_OWNER";

    private static readonly IConfiguration Configuration = new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .AddEnvironmentVariables()
        .Build();

    /// <summary>Connects as <c>hekki_cloud</c>: row-level security applies.</summary>
    public static string? Api => Configuration[ApiKey];

    /// <summary>Connects as <c>hekki_cloud_owner</c>: runs migrations and seeds data, row-level security does not apply.</summary>
    public static string? Owner => Configuration[OwnerKey];

    public static void IgnoreIfMissing()
    {
        if (string.IsNullOrEmpty(Api) || string.IsNullOrEmpty(Owner))
            Assert.Ignore($"{ApiKey} and {OwnerKey} are not set, see README.md");
    }

    public static HekkiCloudDbContext AsOwner() =>
        new(new DbContextOptionsBuilder<HekkiCloudDbContext>().UseNpgsql(Owner).Options);

    /// <summary>A context of the API role that tells the database who is asking, as the API does.</summary>
    public static HekkiCloudDbContext As(IAccessContext access, string? connection = null) =>
        new(new DbContextOptionsBuilder<HekkiCloudDbContext>()
            .UseNpgsql(connection ?? Api)
            .AddInterceptors(new AccessInterceptor(access))
            .Options);
}

public sealed class TestAccess(Guid? clubId, bool isPlatform) : IAccessContext
{
    public static readonly TestAccess Nobody = new(null, false);
    public static readonly TestAccess Platform = new(null, true);

    public static TestAccess Club(Guid clubId) => new(clubId, false);

    public Guid? ClubId => clubId;
    public bool IsPlatform => isPlatform;
}
