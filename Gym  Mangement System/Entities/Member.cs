namespace Gym__Mangement_System.Entities
{
    public class Member:GymUser
    {
       // CreateAt == JoinDate
       
        public string? Photo { get; set; }
        public ICollection<MemberShip> membership { get; set; }
    }
}
