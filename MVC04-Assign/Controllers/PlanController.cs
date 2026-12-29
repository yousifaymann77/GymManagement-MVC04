using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC03_Assign.Contexts;
using MVC03_Assign.Repositories.Classes;
using MVC03_Assign.Repositories.Interfaces;

namespace MVC02_Assign.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepo;

        public PlanController(IPlanRepository planRepo)
        {
            this._planRepo = planRepo;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct);
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id Value";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }


    } 
}
