namespace HekkiCloud.Domain.Access
{
    public class ClubStaff(Guid accountId, Guid clubId, ClubStaffRole role)
    {
        public Guid AccountId { get; private set; } = accountId;
        public Guid ClubId { get; private set; } = clubId;
        public ClubStaffRole Role { get; private set; } = role;

        public void ChangeRole(ClubStaffRole newRole)
        {
            Role = newRole;
        }
    }

    public enum ClubStaffRole
    {
        Admin,
        Cashier,
    }
}
