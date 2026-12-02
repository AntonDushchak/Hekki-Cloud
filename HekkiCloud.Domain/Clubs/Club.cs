namespace HekkiCloud.Domain.Clubs
{
    public class Club(string name, string city)
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public string Name { get; private set; } = name;
        public string City { get; private set; } = city;
        public bool IsActive { get; private set; } = true;
    }
}
