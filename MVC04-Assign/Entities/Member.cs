namespace MVC02_Assign.Entities
{
    public class Member :GymUser
    {
        public string? Photo { get; set; }

        public ICollection<Membership> Memberships { get; set; } = default!;
    }
}
