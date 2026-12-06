using Gym.Management_System.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Gym.Management_System.Controllers
{
    public class PlansController : Controller
    {
        private readonly AppDbContext _Context = new AppDbContext();
        public async Task<IActionResult> Index()
        {
            var Plans = await _Context.Plans.ToListAsync();
            return View(Plans);
        }
    }
}
