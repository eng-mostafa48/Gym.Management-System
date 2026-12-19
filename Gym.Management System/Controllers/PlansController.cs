using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Memberships;
using Gym.Management_System.Repositories.Plans;
using Gym.Management_System.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Gym.Management_System.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepo _Plans;
        private readonly IMembershipRepo _Memberships;

        public PlansController(IPlanRepo plans, IMembershipRepo memberships)
        {
            _Plans = plans;
            _Memberships = memberships;
        }
        public async Task<IActionResult> Index()
        {
            var Plans = await _Plans.GetAllPlansAsync();
            var PlansViewModel = Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });

            return View(PlansViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "This Plan Cant not updated.";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _Plans.GetPlanByIdAsync(id, ct);
            if(plan == null)
            {
                TempData["ErrorMessage"] = "This Plan Cant not updated.";
                return RedirectToAction(nameof(Index));
            }

            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cant not updated.";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships = await _Memberships.AnyAsync(m => m.Id == id && m.EndDate > DateTime.UtcNow, ct);
            if(hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This Plan Cant not updated.";
                return RedirectToAction(nameof(Index));
            }

            var PlanViewModel = new updatePlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };

            return View(PlanViewModel);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, updatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(updatedPlan);

            var plan = await _Plans.GetPlanByIdAsync(id, ct);
            if(plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cant not updated.";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberships = await _Memberships.AnyAsync(m => m.Id == id && m.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This Plan Cant not updated.";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = updatedPlan.Price;
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            var RowsAff = await _Plans.UpdateAsync(ct);

            if(RowsAff > 0)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Plan Fail to update.");
                return View(updatedPlan);
            }
        }

    }

    
}
