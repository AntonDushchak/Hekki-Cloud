using HekkiCloud.Infrastructure.Access;

namespace Api.IntegrationTests;

public class ApiKeySecretTests
{
    [Test]
    public void Key_is_marked_and_safe_to_paste_anywhere()
    {
        var secret = ApiKeySecret.New();

        Assert.Multiple(() =>
        {
            Assert.That(secret.Key, Does.StartWith("hk_"));
            Assert.That(secret.Key, Does.Match("^hk_[A-Za-z0-9_-]{43}$"));
        });
    }

    [Test]
    public void Prefix_is_the_start_of_the_key_and_fits_the_column()
    {
        var secret = ApiKeySecret.New();

        Assert.Multiple(() =>
        {
            Assert.That(secret.Key, Does.StartWith(secret.Prefix));
            Assert.That(secret.Prefix.Length, Is.LessThanOrEqualTo(16));
        });
    }

    [Test]
    public void Hash_of_the_key_matches_the_stored_hash()
    {
        var secret = ApiKeySecret.New();

        Assert.Multiple(() =>
        {
            Assert.That(ApiKeySecret.Hash(secret.Key), Is.EqualTo(secret.Hash));
            Assert.That(secret.Hash, Does.Match("^[0-9a-f]{64}$"));
        });
    }

    [Test]
    public void Every_key_is_new()
    {
        var keys = Enumerable.Range(0, 1000).Select(_ => ApiKeySecret.New().Key).ToList();

        Assert.That(keys, Is.Unique);
    }
}
