using MVC03_Assign.Repositories.Interfaces;
using MVC04_Assign.Services.Interfaces;
using MVC04_Assign.ViewModels.Plan;

namespace MVC04_Assign.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepo;

        public PlanService(IPlanRepository planRepo)
        {
            this._planRepo = planRepo;
        }


        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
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
            return plansViewModel;
        }

        public async Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return null;
            }
            var planVm = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return planVm;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return false;
            }
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
