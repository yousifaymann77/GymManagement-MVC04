using System.ComponentModel.DataAnnotations.Schema;

namespace MVC02_Assign.Entities
{
    public class Membership : BaseEntity
    {
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming" :
                                 StartDate < DateTime.Now && EndDate > DateTime.Now ? "OnGoing" :
                                 "Expired";
        [NotMapped]
        public bool IsActive => StartDate < DateTime.Now && EndDate > DateTime.Now;

    }
}
