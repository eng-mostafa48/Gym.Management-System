using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Memberships;
using Gym.Management_System.Repositories.Plans;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Gym.Management_System.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _plansService;

        public PlansController(IPlanService planService)
        {
            _plansService = planService;
            
        }
        public async Task<IActionResult> Index()
        {
            var PlansViewModel = await _plansService.GetAllPlansAsync();
            return View(PlansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "This Plan Can not Edited.";
                return RedirectToAction(nameof(Index));
            }

            var PlanViewModel = await _plansService.GetPlanToUpdateAsync(id, ct);

            if (PlanViewModel == null)
            {
                TempData["ErrorMessage"] = "This Plan Can not be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(PlanViewModel);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, updatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(updatedPlan);

            var IsUpdated = await _plansService.UpdatePlanAsync(id, updatedPlan, ct);

            if(!IsUpdated)
            {
                TempData["ErrorMessage"] = "Plan Failed Successfully";
                return View(updatedPlan);
            }

            TempData["SuccessMessage"] = "Plan updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var IsToggled = await _plansService.ToggleStatusAsync(id, ct);

            if (IsToggled)
                TempData["SuccessMessage"] = "Plan Status Edited.";
            else
                TempData["ErrorMessage"] = "Plan Status Can not be Edited.";

            return RedirectToAction(nameof(Index));
        }

    }

    
}
