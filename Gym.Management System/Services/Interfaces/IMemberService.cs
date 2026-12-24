using Gym.Management_System.Repositories.Members;
using Gym.Management_System.ViewModels.MemberViewModels;

namespace Gym.Management_System.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int  id, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<updateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id,  updateMemberViewModel model, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
