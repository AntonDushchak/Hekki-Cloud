using HekkiCloud.Domain.Access;

namespace Application.Tests.Access;

public class ApiKeyTests
{
    private static readonly DateTimeOffset Created = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    [Test]
    public void New_key_is_active_and_has_its_scopes()
    {
        var key = NewKey();

        Assert.Multiple(() =>
        {
            Assert.That(key.IsActive, Is.True);
            Assert.That(key.HasScope("racers:read"), Is.True);
            Assert.That(key.HasScope("racers:write"), Is.False);
        });
    }

    [Test]
    public void Revoked_key_has_no_scopes()
    {
        var key = NewKey();

        key.Revoke(Created.AddDays(1));

        Assert.Multiple(() =>
        {
            Assert.That(key.IsActive, Is.False);
            Assert.That(key.HasScope("racers:read"), Is.False);
        });
    }

    [Test]
    public void Second_revoke_keeps_the_first_date()
    {
        var key = NewKey();
        key.Revoke(Created.AddDays(1));

        Assert.Multiple(() =>
        {
            Assert.That(() => key.Revoke(Created.AddDays(2)), Throws.InvalidOperationException);
            Assert.That(key.RevokedAt, Is.EqualTo(Created.AddDays(1)));
        });
    }

    [Test]
    public void Cannot_be_revoked_before_it_was_created()
    {
        var key = NewKey();

        Assert.Multiple(() =>
        {
            Assert.That(() => key.Revoke(Created.AddSeconds(-1)), Throws.ArgumentException);
            Assert.That(key.IsActive, Is.True);
        });
    }

    private static ApiKey NewKey() =>
        new(Guid.NewGuid(), "Kassa", "hk_test", new string('0', 64), ["racers:read"], Created);
}
