namespace Gym__Mangement_System.Entities
{
    public abstract class GymUser:BaseEntity<int>
    {
      
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address address { get; set; }
    }
}
