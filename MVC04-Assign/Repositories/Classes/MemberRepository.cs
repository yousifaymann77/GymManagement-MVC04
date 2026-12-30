using Microsoft.EntityFrameworkCore;
using MVC02_Assign.Entities;
using MVC03_Assign.Contexts;
using MVC04_Assign.Repositories.Interfaces;

namespace MVC04_Assign.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(bool withTracking = false, CancellationToken ct = default)
        {
            if (withTracking) 
            {
                return await _dbContext.Members.ToListAsync(ct);
            }

            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Member?> GetMemberWithActiveAndUpcomingMembershipsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.FirstOrDefaultAsync(M => M.Id == id, ct);
        }
    }
}
