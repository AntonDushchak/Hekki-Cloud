using HekkiCloud.Application.Access;
using HekkiCloud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HekkiCloud.Infrastructure.Access
{
    public class ApiKeyLookup(HekkiCloudDbContext db) : IApiKeyLookup
    {
        public async Task<FoundApiKey?> FindByHashAsync(string hash, CancellationToken cancellationToken)
        {
            return await db.Database.SqlQuery<FoundApiKey>($"SELECT key_id, club_id, scopes FROM find_api_key({hash})")
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
