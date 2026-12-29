using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02_Assign.Entities;
using MVC03_Assign.Contexts;
using MVC03_Assign.Repositories.Classes;
using MVC03_Assign.Repositories.Interfaces;
using MVC04_Assign.ViewModels.Plan;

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
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                DurationDays = p.DurationDays,
                Description = p.Description,
                Price = p.Price,    
                IsActive = p.IsActive,
            });
            return View(plansViewModel);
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
            var planVm = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return View(planVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id , UpdatePlanViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Id is not valid";
                return RedirectToAction(nameof(Index));
            }
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            if (result == 0)
            {
                ModelState.AddModelError("", "Can not update Plan");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }


    } 
}
