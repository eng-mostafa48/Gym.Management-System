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

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct)
        {
            var Trainer = await _trainerService.GetTrainerToUpdate(id, ct);
            if (Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(Trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(model);

            var Res = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (!Res)
            {
                ModelState.AddModelError("", "Trainer Failed To Update");
                return View(model);
            }
           
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var Trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(Trainer);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute] int id,  CancellationToken ct)
        {
            var Res = await _trainerService.DeleteAsync(id, ct);
            if (!Res)
                TempData["ErrorMessage"] = "Trainer Cant't be Deleted";
            else
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
