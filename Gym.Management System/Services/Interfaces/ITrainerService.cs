using Gym.Management_System.Entities;
using Gym.Management_System.ViewModels.TrainerViewModel;

namespace Gym.Management_System.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id,  CancellationToken cancellationToken = default);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int id, CancellationToken cancellationToken = default);
        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct =  default);
    }
}
