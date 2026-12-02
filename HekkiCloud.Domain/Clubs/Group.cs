namespace HekkiCloud.Domain.Clubs
{
    public class GroupClub(Guid groupId, Guid clubId)
    {
        public Guid GroupId { get; private set; } = groupId;
        public Guid ClubId { get; private set; } = clubId;
    }
    public class Group(string name)
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public string Name { get; private set; } = name;
        private readonly List<GroupClub> _clubs = new();
        public IReadOnlyList<GroupClub> Clubs => _clubs.AsReadOnly();
        public bool SharedClients { get; private set; } = false;
        public bool SharedRacers { get; private set; } = false;

        public void AddClub(Guid clubId)
        {
            if (clubId == Guid.Empty)
                throw new ArgumentException("Club id is empty.", nameof(clubId));
            if (_clubs.Any(c => c.ClubId == clubId))
                throw new InvalidOperationException($"Club {clubId} is already in group {Id}.");

            _clubs.Add(new GroupClub(Id, clubId));
        }

        public void RemoveClub(Guid clubId)
        {
            var membership = _clubs.FirstOrDefault(c => c.ClubId == clubId)
                ?? throw new InvalidOperationException($"Club {clubId} is not in group {Id}.");

            _clubs.Remove(membership);
        }

        public void SetSharedClients(bool shared)
        {
            SharedClients = shared;
        }

        public void SetSharedRacers(bool shared)
        {
            SharedRacers = shared;
        }
    }
}
