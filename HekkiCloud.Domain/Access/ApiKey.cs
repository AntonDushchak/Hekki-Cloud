namespace HekkiCloud.Domain.Access
{
    public class ApiKey(Guid clubId, string name, string prefix, string hash, string[] scopes, DateTimeOffset createdAt)
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public Guid ClubId { get; private set; } = clubId;
        public string Name { get; private set; } = name;
        public string Prefix { get; private set; } = prefix;
        public string Hash { get; private set; } = hash;
        public string[] Scopes { get; private set; } = scopes;
        public DateTimeOffset CreatedAt { get; private set; } = createdAt;
        public DateTimeOffset? RevokedAt { get; private set; }
        public bool IsActive => RevokedAt == null;
        
        public void Revoke(DateTimeOffset revokedAt)
        {
            if (RevokedAt != null)
            {
                throw new InvalidOperationException("Key is already revoked");
            }
            if (revokedAt < CreatedAt)
            {
                throw new ArgumentException("RevokedAt must be greater than CreatedAt", nameof(revokedAt));
            }
            RevokedAt = revokedAt;
        }

        public bool HasScope(string scope)
        {
            if (IsActive)
            {
                return Scopes.Contains(scope);
            }
            return false;
        }
    }
}
