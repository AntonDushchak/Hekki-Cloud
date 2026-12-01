using System.Net;

namespace Api.IntegrationTests;

public class HealthTests
{
    [TestCase("/health/live", HttpStatusCode.OK)]
    [TestCase("/health/ready", HttpStatusCode.ServiceUnavailable)]
    [TestCase("/openapi/v1.json", HttpStatusCode.OK)]
    [TestCase("/unknown", HttpStatusCode.NotFound)]
    public async Task Answers_without_database(string path, HttpStatusCode expected)
    {
        await using var factory = new ApiFactory(ApiFactory.UnreachableDatabase);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.That(response.StatusCode, Is.EqualTo(expected));
    }

    [Test]
    public async Task Is_ready_with_database()
    {
        var connection = Environment.GetEnvironmentVariable("HEKKI_CLOUD_TEST_DB");
        if (string.IsNullOrEmpty(connection))
            Assert.Ignore("HEKKI_CLOUD_TEST_DB is not set");

        await using var factory = new ApiFactory(connection!);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health/ready");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public void Does_not_start_without_connection_string()
    {
        using var factory = new ApiFactory("");

        Assert.That(() => factory.CreateClient(), Throws.InvalidOperationException);
    }
}
