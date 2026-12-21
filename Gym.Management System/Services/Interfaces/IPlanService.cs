using Gym.Management_System.ViewModels.PlanViewModels;

namespace Gym.Management_System.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<updatePlanViewModel?> GetPlanToUpdateAsync(int Id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int Id, updatePlanViewModel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
    }
}
