namespace HekkiCloud.Application.Access
{
    public interface IAccessContext
    {
        Guid? ClubId { get; }
        bool IsPlatform { get; }
    }
}
