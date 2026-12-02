namespace HekkiCloud.Domain.Access
{
    public class AuditEntry(DateTimeOffset occurredAt, Guid? accountId, Guid? clubId, string action, string entityType, Guid entityId, string details)
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public DateTimeOffset OccurredAt { get; private set; } = occurredAt;
        public Guid? AccountId { get; private set; } = accountId;
        public Guid? ClubId { get; private set; } = clubId;
        public string Action { get; private set; } = action;
        public string EntityType { get; private set; } = entityType;
        public Guid EntityId { get; private set; } = entityId;
        public string Details { get; private set; } = details;
    }
}
