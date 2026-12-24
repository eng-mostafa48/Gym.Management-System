using AutoMapper;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Members;
using Gym.Management_System.Repositories.Memberships;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.MemberViewModels;
using System.Reflection.Metadata.Ecma335;

namespace Gym.Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _memberRepo;
        private readonly IMapper _mapper;
        private readonly IMembershipRepo _membershipRepo;

        public MemberService(IMemberRepo memberRepo, IMapper mapper, IMembershipRepo membershipRepo)
        {
            _memberRepo = memberRepo;
            _mapper = mapper;
            _membershipRepo = membershipRepo;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!IsOld)
                return false;

            var emailExist = await _memberRepo.AnyAsync(m => m.Email == model.Email, ct);
            var phoneExist = await _memberRepo.AnyAsync(m => m.Phone == model.Phone, ct);

            if (emailExist && phoneExist)
                return false;

            var member = _mapper.Map<Member>(model);
            return await _memberRepo.CreateAsync(member, ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var hasActiveMembership = await _membershipRepo.AnyAsync(ms=>ms.MemberId == id && ms.EndDate >  DateTime.UtcNow, ct);
            if(hasActiveMembership) return false;

            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, true , ct);
            if(member == null) return false;

            return await _memberRepo.DeleteAsync(member, ct) > 0;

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

        public async Task<updateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {

            var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, ct:ct);
            if (member == null)
                return null;

            var ViewModel = _mapper.Map<updateMemberViewModel>(member);

            return ViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, updateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailExist = await _memberRepo.AnyAsync(m=>m.Email == model.Email &&  m.Id != id, ct:ct);
            if(EmailExist) return false;

            var PhoneExist = await _memberRepo.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct: ct);
            if(PhoneExist) return false;

            var member = await _memberRepo.FirstOrDefaultAsync(m=>m.Id == id, Tracked:true, ct:ct);
            if (member == null) return false;

            _mapper.Map(model, member);

            return await _memberRepo.UpdateAsync(ct) > 0;

        }
    }
}
