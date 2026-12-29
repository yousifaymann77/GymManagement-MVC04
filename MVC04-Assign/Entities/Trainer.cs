using MVC02_Assign.Entities.Enums;

namespace MVC02_Assign.Entities
{
    public class Trainer : GymUser
    {
        public DateOnly HireDate { get; set; }
        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
