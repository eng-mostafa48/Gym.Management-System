using Gym.Management_System.Contexts;
using Gym.Management_System.Repositories.Memberships;
using Gym.Management_System.Repositories.Plans;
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
            return View(Plans);
        }

        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct)
        {
            if(id <= 0) 
                return RedirectToAction(nameof(Index));

            var plan = await _Plans.GetPlanByIdAsync(id, ct);
            if(plan == null)
                return RedirectToAction(nameof(Index));

            if(!plan.IsActive)
                return RedirectToAction(nameof(Index));

            var hasActiveMemberships = await _Memberships.AnyAsync(m => m.Id == id && m.EndDate > DateTime.UtcNow, ct);
            if(hasActiveMemberships)
                return RedirectToAction(nameof(Index));

            return View(plan);

        }
    }

    
}
