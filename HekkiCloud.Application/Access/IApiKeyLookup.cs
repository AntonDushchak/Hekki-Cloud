namespace HekkiCloud.Application.Access
{
    public record FoundApiKey(Guid KeyId, Guid ClubId, string[] Scopes);

    public interface IApiKeyLookup
    {
        Task<FoundApiKey?> FindByHashAsync(string hash, CancellationToken cancellationToken);
    }
}
