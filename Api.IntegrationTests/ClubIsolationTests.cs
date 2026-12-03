using HekkiCloud.Domain.Access;
using HekkiCloud.Domain.Clubs;
using HekkiCloud.Infrastructure.Access;
using HekkiCloud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Api.IntegrationTests;

/// <summary>
/// Two clubs in one database must not see or change each other's data.
/// Club A is in a group, club B is not. Each test connects as the API role and says who is asking.
/// </summary>
[NonParallelizable]
public class ClubIsolationTests
{
    private const string InsufficientPrivilege = "42501";

    private static readonly Guid AccountId = Guid.NewGuid();
    private Club _clubA = null!;
    private Club _clubB = null!;
    private Track _trackA = null!;
    private Track _trackB = null!;
    private Group _group = null!;
    private ApiKey _keyA = null!;
    private ApiKey _revokedKeyA = null!;

    [OneTimeSetUp]
    public async Task CreateTwoClubs()
    {
        TestDatabase.IgnoreIfMissing();

        await using var db = TestDatabase.AsOwner();
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("""
            TRUNCATE api_keys, audit_log, club_staff, group_clubs, groups, tracks, clubs, accounts CASCADE;
            REVOKE ALL ON "__EFMigrationsHistory" FROM hekki_cloud;
            """);

        _clubA = new Club("Club A", "Cherkasy");
        _clubB = new Club("Club B", "Kyiv");
        _trackA = new Track(_clubA.Id, "Track A");
        _trackB = new Track(_clubB.Id, "Track B");
        _group = new Group("League");
        _group.AddClub(_clubA.Id);
        _keyA = Key(_clubA.Id);
        _revokedKeyA = Key(_clubA.Id);
        _revokedKeyA.Revoke(DateTimeOffset.UtcNow);

        db.AddRange(_clubA, _clubB, _trackA, _trackB, _group);
        db.Add(new Account { Id = AccountId, UserName = "staff", NormalizedUserName = "STAFF" });
        db.AddRange(
            new ClubStaff(AccountId, _clubA.Id, ClubStaffRole.Admin),
            new ClubStaff(AccountId, _clubB.Id, ClubStaffRole.Cashier),
            Entry(_clubA.Id, "a"),
            Entry(_clubB.Id, "b"),
            Entry(null, "platform"),
            _keyA, _revokedKeyA, Key(_clubB.Id));
        await db.SaveChangesAsync();
    }

    [Test]
    public async Task Nobody_sees_nothing()
    {
        await using var db = TestDatabase.As(TestAccess.Nobody);

        Assert.Multiple(async () =>
        {
            Assert.That(await db.Clubs.CountAsync(), Is.Zero);
            Assert.That(await db.Tracks.CountAsync(), Is.Zero);
            Assert.That(await db.Set<Group>().CountAsync(), Is.Zero);
            Assert.That(await db.Set<ClubStaff>().CountAsync(), Is.Zero);
            Assert.That(await db.Set<AuditEntry>().CountAsync(), Is.Zero);
            Assert.That(await db.Set<ApiKey>().CountAsync(), Is.Zero);
        });
    }

    [Test]
    public async Task Club_sees_only_its_own_rows()
    {
        await using var db = TestDatabase.As(TestAccess.Club(_clubA.Id));

        Assert.Multiple(async () =>
        {
            Assert.That(await db.Clubs.Select(x => x.Name).ToListAsync(), Is.EqualTo(new[] { "Club A" }));
            Assert.That(await db.Tracks.Select(x => x.Name).ToListAsync(), Is.EqualTo(new[] { "Track A" }));
            Assert.That(await db.Set<Group>().Select(x => x.Name).ToListAsync(), Is.EqualTo(new[] { "League" }));
            Assert.That(await db.Set<ClubStaff>().Select(x => x.ClubId).ToListAsync(), Is.EqualTo(new[] { _clubA.Id }));
            Assert.That(await db.Set<AuditEntry>().Select(x => x.Action).ToListAsync(), Is.EqualTo(new[] { "a" }));
            Assert.That(await db.Set<ApiKey>().Select(x => x.ClubId).Distinct().ToListAsync(), Is.EqualTo(new[] { _clubA.Id }));
        });
    }

    [Test]
    public async Task Club_outside_the_group_does_not_see_it()
    {
        await using var db = TestDatabase.As(TestAccess.Club(_clubB.Id));

        Assert.That(await db.Set<Group>().CountAsync(), Is.Zero);
    }

    [Test]
    public async Task Platform_sees_all_rows()
    {
        await using var db = TestDatabase.As(TestAccess.Platform);

        Assert.Multiple(async () =>
        {
            Assert.That(await db.Clubs.CountAsync(), Is.EqualTo(2));
            Assert.That(await db.Tracks.CountAsync(), Is.EqualTo(2));
            Assert.That(await db.Set<AuditEntry>().CountAsync(), Is.EqualTo(3));
        });
    }

    [Test]
    public async Task Club_cannot_add_a_track_to_another_club()
    {
        await using var db = TestDatabase.As(TestAccess.Club(_clubA.Id));
        db.Tracks.Add(new Track(_clubB.Id, "Stolen"));

        var error = Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        Assert.That(error!.InnerException, Is.TypeOf<PostgresException>()
            .With.Property(nameof(PostgresException.SqlState)).EqualTo(InsufficientPrivilege));
    }

    [Test]
    public async Task Club_cannot_move_its_track_to_another_club()
    {
        await using var db = TestDatabase.As(TestAccess.Club(_clubA.Id));

        var error = Assert.ThrowsAsync<PostgresException>(() => db.Tracks
            .Where(x => x.Id == _trackA.Id)
            .ExecuteUpdateAsync(x => x.SetProperty(t => t.ClubId, _clubB.Id)));

        Assert.That(error!.SqlState, Is.EqualTo(InsufficientPrivilege));
    }

    [Test]
    public async Task Club_cannot_change_or_delete_rows_of_another_club()
    {
        await using var db = TestDatabase.As(TestAccess.Club(_clubA.Id));

        var renamed = await db.Tracks.Where(x => x.Id == _trackB.Id)
            .ExecuteUpdateAsync(x => x.SetProperty(t => t.Name, "Renamed"));
        var deleted = await db.Tracks.Where(x => x.Id == _trackB.Id).ExecuteDeleteAsync();

        Assert.Multiple(() =>
        {
            Assert.That(renamed, Is.Zero);
            Assert.That(deleted, Is.Zero);
        });
    }

    [Test]
    public async Task Club_cannot_change_clubs_or_groups()
    {
        await using var db = TestDatabase.As(TestAccess.Club(_clubA.Id));

        var renamed = await db.Clubs.Where(x => x.Id == _clubA.Id)
            .ExecuteUpdateAsync(x => x.SetProperty(c => c.Name, "Renamed"));
        db.Add(new Group("Own group"));

        Assert.Multiple(() =>
        {
            Assert.That(renamed, Is.Zero);
            Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        });
    }

    [Test]
    public async Task Reused_connection_does_not_keep_the_previous_club()
    {
        // One connection in the pool: every context gets the connection the previous one used.
        var oneConnection = new NpgsqlConnectionStringBuilder(TestDatabase.Api) { MaxPoolSize = 1 }.ConnectionString;
        var steps = new (TestAccess Access, string[] Tracks)[]
        {
            (TestAccess.Club(_clubA.Id), ["Track A"]),
            (TestAccess.Club(_clubB.Id), ["Track B"]),
            (TestAccess.Nobody, []),
            (TestAccess.Platform, ["Track A", "Track B"]),
            (TestAccess.Club(_clubA.Id), ["Track A"]),
            (TestAccess.Nobody, []),
        };

        foreach (var (access, expected) in steps)
        {
            await using var db = TestDatabase.As(access, oneConnection);
            var tracks = await db.Tracks.OrderBy(x => x.Name).Select(x => x.Name).ToListAsync();

            Assert.That(tracks, Is.EqualTo(expected), $"club {access.ClubId}, platform {access.IsPlatform}");
        }
    }

    [Test]
    public async Task Key_lookup_finds_only_active_keys()
    {
        // The API does not know the club yet, so it looks the key up as nobody.
        await using var db = TestDatabase.As(TestAccess.Nobody);

        Assert.Multiple(async () =>
        {
            Assert.That(await FindClub(db, _keyA.Hash), Is.EqualTo(new[] { _clubA.Id }));
            Assert.That(await FindClub(db, _revokedKeyA.Hash), Is.Empty);
            Assert.That(await FindClub(db, new string('0', 64)), Is.Empty);
        });
    }

    private static async Task<Guid[]> FindClub(HekkiCloudDbContext db, string hash)
    {
        var found = await new ApiKeyLookup(db).FindByHashAsync(hash, CancellationToken.None);
        return found is null ? [] : [found.ClubId];
    }

    private static ApiKey Key(Guid clubId)
    {
        var secret = ApiKeySecret.New();
        return new(clubId, "test", secret.Prefix, secret.Hash, ["racers:read"], DateTimeOffset.UtcNow.AddMinutes(-1));
    }

    private static AuditEntry Entry(Guid? clubId, string action) =>
        new(DateTimeOffset.UtcNow, AccountId, clubId, action, "test", Guid.NewGuid(), "{}");
}
