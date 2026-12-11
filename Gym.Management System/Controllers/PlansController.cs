using Gym.Management_System.Contexts;
using Gym.Management_System.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Gym.Management_System.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepo _Plans;

        public PlansController(IPlanRepo plans)
        {
            _Plans = plans;
        }
        public async Task<IActionResult> Index()
        {
            var Plans = await _Plans.GetAllPlansAsync();
            return View(Plans);
        }
    }
}
