namespace Gym__Mangement_System.Entities
{
    public class Plan:BaseEntity<int>
    {
      
        public   string Name { get; set; }  
        public string Description { get; set; } 
        public decimal Price { get; set; }      
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip> membership { get; set; }

    }
}
