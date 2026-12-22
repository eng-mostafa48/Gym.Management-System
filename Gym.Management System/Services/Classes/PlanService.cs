using AutoMapper;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Memberships;
using Gym.Management_System.Repositories.Plans;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.PlanViewModels;
using Microsoft.VisualBasic;
using System.Numerics;

namespace Gym.Management_System.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IMembershipRepo _membershipRepo;
        private readonly IPlanRepo _PlanRepo;
        private readonly IMapper _mapper;
        public PlanService(IPlanRepo planRepo, IMembershipRepo membershipRepo, IMapper mapper)
        {
            _PlanRepo = planRepo;
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var Plans = await _PlanRepo.GetAllPlansAsync();
            var PlansViewModel = _mapper.Map<IEnumerable<PlanViewModel>>(Plans);
          
            return PlansViewModel;
        }

        public async Task<updatePlanViewModel?> GetPlanToUpdateAsync(int Id, CancellationToken ct = default)
        {
            var plan = await _PlanRepo.GetPlanByIdAsync(Id, ct);
            if (plan == null)
                return null;

            if (!plan.IsActive)
                return null;
            bool hasActiveMemberships = await HasActiveMembership(Id, ct);
            if (hasActiveMemberships)
                return null;

            var PlanViewModel = _mapper.Map<updatePlanViewModel>(plan);

           return PlanViewModel;
        }

        private async Task<bool> HasActiveMembership(int Id, CancellationToken ct)
        {
            return await _membershipRepo.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.UtcNow, ct = default);
        }

        public async Task<bool> UpdatePlanAsync(int Id, updatePlanViewModel updatedPlan , CancellationToken ct = default)
        {
            var plan = await _PlanRepo.GetPlanByIdAsync(Id, ct);
            if (plan == null || !plan.IsActive)
                return false;

            var hasActiveMemberships = await HasActiveMembership(Id, ct);
            if (hasActiveMemberships)
                return false;

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            var RowsAff = await _PlanRepo.UpdateAsync(ct);

            return RowsAff > 0;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _PlanRepo.GetPlanByIdAsync(id, ct);
            if (plan == null)
                return false;

            if (plan.IsActive && await HasActiveMembership(id, ct))
                return false;

            plan.IsActive = !plan.IsActive;

            return await _PlanRepo.UpdateAsync(ct) > 0;
        }
    }
}
