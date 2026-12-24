using AutoMapper;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Trainers;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.TrainerViewModel;

namespace Gym.Management_System.Services.Classes
{
    public class TrainerService(ITrainerRepo _trainerRepo, IMapper _mapper) : ITrainerService
    {
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken cancellationToken = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!IsOld)
                return false;

            var emailExist = await _trainerRepo.AnyAsync(m => m.Email == model.Email, cancellationToken);
            var phoneExist = await _trainerRepo.AnyAsync(m => m.Phone == model.Phone, cancellationToken);

            if (emailExist && phoneExist)
                return false;

            var member = _mapper.Map<Trainer>(model);
            return await _trainerRepo.CreateAsync(member, cancellationToken) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
        {
            var members = await _trainerRepo.GetAllTrainersAsync(cancellationToken);
            var membersViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(members);

            return membersViewModel;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepo.GetTrainerById(id, cancellationToken);

            if(trainer == null) return null;

            var model = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return model;
        }
    }
}
