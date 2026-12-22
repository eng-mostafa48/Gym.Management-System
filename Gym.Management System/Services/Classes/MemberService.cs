using AutoMapper;
using Gym.Management_System.Repositories.Members;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.MemberViewModels;

namespace Gym.Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _memberRepo;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepo memberRepo, IMapper mapper)
        {
            _memberRepo = memberRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members =await _memberRepo.GetAllMembersAsync(ct);
            var MembersViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(Members);

            return MembersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var Member = await _memberRepo.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, ct);
             if (Member == null) 
                return null;

            var MemberDetailsViewModel =_mapper.Map<MemberDetailsViewModel>(Member);

            return MemberDetailsViewModel;
        }
    }
}
