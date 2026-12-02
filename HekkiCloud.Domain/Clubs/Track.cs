namespace HekkiCloud.Domain.Clubs
{
    public class Track(Guid clubId, string name)
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public Guid ClubId { get; private set; } = clubId;
        public string Name { get; private set; } = name;
    }
}
