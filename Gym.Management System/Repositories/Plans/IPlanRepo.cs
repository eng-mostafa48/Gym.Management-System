using Gym.Management_System.Entities;
using System.Threading.Tasks;

namespace Gym.Management_System.Repositories.Plans
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int PlanId,  CancellationToken ct = default);   

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
