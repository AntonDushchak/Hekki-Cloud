using HekkiCloud.Application.Access;
using HekkiCloud.Application.Clubs;
using HekkiCloud.Domain.Clubs;
using HekkiCloud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HekkiCloud.Infrastructure.Clubs
{
    public class ClubQueries(HekkiCloudDbContext dbContext, IAccessContext access) : IClubQueries
    {
        public async Task<Club?> GetCurrentAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Clubs.SingleOrDefaultAsync(x => x.Id == access.ClubId, cancellationToken);
        }
    }
}
