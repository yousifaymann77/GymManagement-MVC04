using MVC02_Assign.Entities;

namespace MVC04_Assign.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(bool withTracking = false , CancellationToken ct =  default);
        Task<Member?> GetMemberWithActiveAndUpcomingMembershipsAsync(int id , CancellationToken ct  = default);
    }

}
