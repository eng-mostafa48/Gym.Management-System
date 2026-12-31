using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Generic;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Members
{
    public interface IMemberRepo : IGenericRepo<Member>
    {
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,  CancellationToken ct = default);

    }
}
