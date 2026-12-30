using MVC04_Assign.Repositories.Interfaces;
using MVC04_Assign.Services.Interfaces;
using MVC04_Assign.ViewModels.Member;

namespace MVC04_Assign.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            this._memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct : ct);
            var membersVm = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,    
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });
            return membersVm;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithActiveAndUpcomingMembershipsAsync(id, ct);
            if (member is null)
            {
                return null;
            }
            var memberVm = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNo}-{member.Address.Street}-{member.Address.City}",
                MembershipStatus = member.Memberships.FirstOrDefault()?.Status,
                MembershipStartDate=member.Memberships.FirstOrDefault()?.StartDate.ToString(),
                MembershipEndDate = member.Memberships.FirstOrDefault()?.EndDate.ToString(),
                PlanName = member.Memberships.FirstOrDefault()?.Plan.Name
            };
            return memberVm;
        }
    }
}
