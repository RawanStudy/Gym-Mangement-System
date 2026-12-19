namespace Gym__Mangement_System.Entities;

public class Trainer:GymUser
{
   
   // CreatedAt == HireDate 
    public Specialist specialist { get; set; }  
    public ICollection<Session> sessions { get; set; }
}