namespace Gym.Management_System.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public decimal Price {  get; set; }
        public string Description { get; set; } = default!;
        public int DurationDays {  get; set; }
        public bool IsActive { get; set; }

        public ICollection<MemberShip> PlanSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}
