namespace Gym__Mangement_System.ViewModel.Members
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        // Currant plan
        public string ? PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
