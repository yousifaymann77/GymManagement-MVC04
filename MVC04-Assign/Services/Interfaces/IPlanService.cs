using MVC04_Assign.ViewModels.Plan;

namespace MVC04_Assign.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default!);
        Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int id , CancellationToken ct = default!);
        Task<bool> UpdateAsync(int id , UpdatePlanViewModel model ,CancellationToken ct = default!);
        Task<bool> ToggleStatusAsync(int id ,CancellationToken ct= default!);
    }
}
