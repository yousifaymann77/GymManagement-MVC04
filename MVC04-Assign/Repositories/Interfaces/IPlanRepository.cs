using MVC02_Assign.Entities;

namespace MVC03_Assign.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default!);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct);
        Task<int> UpdateAsync(CancellationToken ct = default!);
    }
}
