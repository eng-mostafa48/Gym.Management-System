using Gym.Management_System.Entities;

namespace Gym.Management_System.Repositories.Members
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,  CancellationToken ct = default);
    }
}
