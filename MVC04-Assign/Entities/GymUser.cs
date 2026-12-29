using MVC02_Assign.Entities.Enums;

namespace MVC02_Assign.Entities
{
    public abstract class GymUser :BaseEntity 
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Adderss Address { get; set; } = default!;

        public DateOnly DateOfBirth { get; set; }
        
        public Gender MyProperty { get; set; }
    }
}
