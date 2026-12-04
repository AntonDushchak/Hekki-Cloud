using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using HekkiCloud.Contracts.Clubs;
using HekkiCloud.Domain.Access;
using HekkiCloud.Domain.Clubs;
using HekkiCloud.Infrastructure.Access;
using Microsoft.EntityFrameworkCore;

namespace Api.IntegrationTests;

/// <summary>
/// GET /v1/club through the whole chain: key header → find_api_key → club → row-level security → response.
/// </summary>
[NonParallelizable]
public class ClubEndpointTests
{
    private ApiFactory _factory = null!;
    private Club _clubA = null!;
    private Club _clubB = null!;
    private string _keyA = null!;
    private string _keyB = null!;
    private string _revokedKeyA = null!;

    [OneTimeSetUp]
    public async Task CreateClubsWithKeys()
    {
        TestDatabase.IgnoreIfMissing();

        await using var db = TestDatabase.AsOwner();
        await db.Database.MigrateAsync();

        _clubA = new Club("Endpoint A", "Cherkasy");
        _clubB = new Club("Endpoint B", "Kyiv");
        db.AddRange(_clubA, _clubB);

        _keyA = AddKey(db, _clubA.Id);
        _keyB = AddKey(db, _clubB.Id);
        _revokedKeyA = AddKey(db, _clubA.Id, revoked: true);
        await db.SaveChangesAsync();

        _factory = new ApiFactory(TestDatabase.Api!);
    }

    [OneTimeTearDown]
    public async Task StopApi()
    {
        if (_factory is not null)
            await _factory.DisposeAsync();
    }

    [Test]
    public async Task Key_returns_its_own_club()
    {
        using var response = await Get(_keyA);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var club = await response.Content.ReadFromJsonAsync<ClubResponse>();
        Assert.That(club, Is.EqualTo(new ClubResponse(_clubA.Id, "Endpoint A", "Cherkasy")));
    }

    [Test]
    public async Task Another_key_returns_another_club()
    {
        using var response = await Get(_keyB);

        var club = await response.Content.ReadFromJsonAsync<ClubResponse>();
        Assert.That(club!.Id, Is.EqualTo(_clubB.Id));
    }

    [TestCase(null)]
    [TestCase("hk_unknown")]
    [TestCase("")]
    public async Task Without_a_valid_key_is_unauthorized(string? key)
    {
        using var response = await Get(key);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Revoked_key_is_unauthorized()
    {
        using var response = await Get(_revokedKeyA);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Key_of_an_inactive_club_is_unauthorized()
    {
        await using var db = TestDatabase.AsOwner();
        var club = new Club("Endpoint inactive", "Lviv");
        db.Add(club);
        var key = AddKey(db, club.Id);
        await db.SaveChangesAsync();

        using var before = await Get(key);
        await db.Clubs.Where(x => x.Id == club.Id).ExecuteUpdateAsync(x => x.SetProperty(c => c.IsActive, false));
        using var after = await Get(key);

        Assert.Multiple(() =>
        {
            Assert.That(before.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(after.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    [Test]
    public async Task Other_authorization_schemes_are_unauthorized()
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "dXNlcjpwYXNz");

        using var response = await client.GetAsync("/v1/club");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    private async Task<HttpResponseMessage> Get(string? key)
    {
        using var client = _factory.CreateClient();
        if (key is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        return await client.GetAsync("/v1/club");
    }

    private static string AddKey(DbContext db, Guid clubId, bool revoked = false)
    {
        var secret = ApiKeySecret.New();
        var key = new ApiKey(clubId, "test", secret.Prefix, secret.Hash, ["racers:read"], DateTimeOffset.UtcNow.AddMinutes(-1));
        if (revoked)
            key.Revoke(DateTimeOffset.UtcNow);
        db.Add(key);
        return secret.Key;
    }
}
