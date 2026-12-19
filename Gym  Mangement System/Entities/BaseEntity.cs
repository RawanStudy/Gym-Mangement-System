namespace Gym__Mangement_System.Entities
{
    public class BaseEntity <Tkey>
    {
        public Tkey Id { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
    }
}
