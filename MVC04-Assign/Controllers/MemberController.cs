using Microsoft.AspNetCore.Mvc;
using MVC04_Assign.Services.Interfaces;

namespace MVC04_Assign.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
         {
            this._memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default!)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct = default!)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
    }
}
