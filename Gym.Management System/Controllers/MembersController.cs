using Gym.Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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

            if(MemberDetails == null)
            {
                TempData["ErrorMessage"] = "Member does not exist.";
                return RedirectToAction(nameof(Index));
            }

            return View(MemberDetails);
        }
    }
}
