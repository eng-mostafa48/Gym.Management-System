using Gym.Management_System.Entities;
using Gym.Management_System.Entities.Enums;

namespace Gym.Management_System.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string Address { get; set; } = null!;

        public string DateOfBirth { get; set; } = null!;

        public string? PlanName {  get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }

    }
}
