using Gym.Management_System.Entities;
using System.Threading.Tasks;

namespace Gym.Management_System.Repositories
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);
           
    }
}
