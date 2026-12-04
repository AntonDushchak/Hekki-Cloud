using HekkiCloud.Domain.Clubs;

namespace HekkiCloud.Application.Clubs
{
    public interface IClubQueries
    {
        Task<Club?> GetCurrentAsync(CancellationToken cancellationToken);
    }
}
