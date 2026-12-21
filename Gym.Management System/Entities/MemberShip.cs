namespace Gym.Management_System.Entities
{
    public class MemberShip : BaseEntity
    {
        public DateTime StartDate {  get; set; }
        public DateTime EndDate { get; set; }

        public Plan Plan { get; set; } = default!;
        public int PlanId {  get; set; }
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }

        public string Status => StartDate > DateTime.UtcNow ? "Upcoming" : EndDate > DateTime.UtcNow? "Active" : "Expired";
    }
}
