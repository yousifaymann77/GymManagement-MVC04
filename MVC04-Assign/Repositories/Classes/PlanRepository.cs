using Microsoft.EntityFrameworkCore;
using MVC02_Assign.Entities;
using MVC03_Assign.Contexts;
using MVC03_Assign.Repositories.Interfaces;

namespace MVC03_Assign.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext gymDbContext)
        {
            this._dbContext = gymDbContext;
        }
                

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
