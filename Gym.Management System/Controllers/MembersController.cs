using Gym.Management_System.Services.Interfaces;
using Gym.Management_System.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Gym.Management_System.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Members = await _memberService.GetAllMembersAsync(ct);
            return View(Members);
        }

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var MemberDetails = await _memberService.GetMemberDetailsAsync(id, ct);

            if (MemberDetails == null)
            {
                TempData["ErrorMessage"] = "Member does not exist.";
                return RedirectToAction(nameof(Index));
            }

            return View(MemberDetails);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if(!ModelState.IsValid)
                return View(model);

            var res = await _memberService.CreateMemberAsync(model, ct);

            if(!res)
            {
                ModelState.AddModelError("","Email Or Phone Or Date Of Birth Invalid");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "No Members With this Id";
                return RedirectToAction(nameof(Index));
            }

            var member = await _memberService.GetMemberToUpdate(id , ct);
            if(member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, updateMemberViewModel model, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "No Members With this Id";
                return RedirectToAction(nameof(Index));
            }

           if(!ModelState.IsValid)
                return View(model);

           var res = await _memberService.UpdateMemberAsync(id , model, ct);
            if(!res)
            {
                ModelState.AddModelError("", "Email and Phone Must be Unique");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute]int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id";
                return RedirectToAction(nameof(Index));
            }

            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member == null)
            {
                
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirm([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id";
                return RedirectToAction(nameof(Index));
            }

            var Res = await _memberService.DeleteMemberAsync(id, ct);
            if(!Res)
            {
                TempData["ErrorMessage"] = "Can not Delete this Member";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Member Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
