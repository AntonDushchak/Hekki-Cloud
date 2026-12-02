using HekkiCloud.Application.Access;

namespace HekkiCloud.Api.Access
{
    public class AccessContext() : IAccessContext
    {
        public Guid? ClubId { get; private set; }

        public bool IsPlatform { get; private set; }

        public void UseClub(Guid clubId)
        {
            ClubId = clubId;
            IsPlatform = false;
        }

        public void UsePlatform()
        {
            ClubId = null;
            IsPlatform = true;
        }

        public bool IsClub(Guid clubId)
        {
            if (!ClubId.HasValue)
            {
                return false;
            }
            return ClubId == clubId;
        }
    }
}
