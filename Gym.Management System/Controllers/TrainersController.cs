using Gym.Management_System.Services.Classes;
using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.MemberViewModels;
using Gym.Management_System.ViewModels.TrainerViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Gym.Management_System.Controllers
{
    public class TrainersController(ITrainerService _trainerService) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _trainerService.GetAllTrainersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute]int Id, CancellationToken ct)
        {
            if (Id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Trainer Id";
                return RedirectToAction(nameof(Index));
            }

            var trainer = await _trainerService.GetTrainerDetailsAsync(Id, ct);
            if(trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var res = await _trainerService.CreateTrainerAsync(model, ct);

            if (!res)
            {
                ModelState.AddModelError("", "Email Or Phone Or Date Of Birth Invalid");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer Created";
            return RedirectToAction(nameof(Index));
        }
    }
}
