using System.ComponentModel.DataAnnotations;

namespace Gym.Management_System.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage ="Price Must be Required")]
        [Range(0.1, 2000, ErrorMessage = "Price must be greater than zero")]
        public decimal Price {  get; set; }

        [Required(ErrorMessage = "Description Must be Required")]
        [StringLength(200 , MinimumLength = 5, ErrorMessage = "Description Must be between 5 and 200")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration Days Must be Required")]
        [Range(1, 365, ErrorMessage = "Duration Days Must be between 1 and 365")]
        public int DurationDays {  get; set; }
        public bool IsActive { get; set; }

        public ICollection<MemberShip> PlanSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}
