using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02_Assign.Entities;
using MVC03_Assign.Contexts;
using MVC03_Assign.Repositories.Classes;
using MVC03_Assign.Repositories.Interfaces;
using MVC04_Assign.Services.Interfaces;
using MVC04_Assign.ViewModels.Plan;

namespace MVC02_Assign.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            this._planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModel = await _planService.GetAllAsync(ct);
            return View(plansViewModel);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Id Value";
                return RedirectToAction(nameof(Index));
            }

            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id , UpdatePlanViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            
            var result = await _planService.UpdateAsync(id,model,ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct)
        {
            var result = await _planService.ToggleStatusAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status changed Successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Can't Change plan status";
            }
            return RedirectToAction(nameof(Index));
        }

    } 
}
