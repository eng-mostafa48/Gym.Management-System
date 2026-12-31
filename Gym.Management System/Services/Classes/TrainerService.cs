using AutoMapper;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Generic;
using Gym.Management_System.Repositories.Sessions;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.TrainerViewModel;

namespace Gym.Management_System.Services.Classes
{
    public class TrainerService(IGenericRepo<Trainer> _trainerRepo, ISessionRepo _sessionRepo,IMapper _mapper) : ITrainerService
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

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
           var HasSessions = await _sessionRepo.AnyAsync(s=>s.TrainerId == id, ct);
            if(HasSessions) return false;

            var trainer = await _trainerRepo.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (trainer == null) return false;

            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
        {
            var members = await _trainerRepo.GetAllAsync(cancellationToken);
            var membersViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(members);

            return membersViewModel;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t=>t.Id==id, ct: cancellationToken);

            if(trainer == null) return null;

            var model = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return model;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdate(int id, CancellationToken cancellationToken = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.Id == id, Tracked: true, cancellationToken);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken cancellationToken = default)
        {
            var EmailExist = await _trainerRepo.AnyAsync(t => t.Email == model.Email && t.Id != id, cancellationToken);
            if(EmailExist) return false;

            var PhoneExist = await _trainerRepo.AnyAsync(t => t.Phone == model.Phone && t.Id != id, cancellationToken);
            if (PhoneExist) return false;

            var trainer = await _trainerRepo.FirstOrDefaultAsync(t => t.Id == id, Tracked: true, cancellationToken);
            if(trainer == null) return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialties = model.Specialties;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;
            trainer.UpdatedAt = DateTime.UtcNow;

            return await _trainerRepo.UpdateAsync(cancellationToken) > 0;

        }
    }
}
