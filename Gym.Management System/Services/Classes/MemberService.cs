using Gym.Management_System.Repositories.Members;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.MemberViewModels;

namespace Gym.Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _memberRepo;

        public MemberService(IMemberRepo memberRepo)
        {
            _memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members =await _memberRepo.GetAllMembersAsync(ct);
            var MembersViewModel = Members.Select(m =>
            new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return MembersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var Member = await _memberRepo.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, ct);
             if (Member == null) 
                return null;

            var MemberDetailsViewModel = new MemberDetailsViewModel()
            {
                Id = Member.Id,
                Name = Member.Name,
                Email = Member.Email,
                Phone = Member.Phone,
                Gender = Member.Gender.ToString(),
                Address = Member.Address.ToString(),
                DateOfBirth = Member.DOB.ToShortDateString(),
                PlanName = Member.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
                MembershipStartDate = Member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndDate = Member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus = Member.MemberSubscriptions.FirstOrDefault()?.Status
            };

            return MemberDetailsViewModel;
        }
    }
}
