using Microsoft.AspNetCore.Mvc.Formatters;
using System.ComponentModel.DataAnnotations;

namespace Gym__Mangement_System.ViewModel.Plans
{
    public class EditPlanViewModel
    {
        
        [Display(Name ="Name")]
        public string PlanName { get; set; }
        [Required (ErrorMessage ="Description is Required")]
        [StringLength (200, MinimumLength =5, ErrorMessage ="Descrition Lenght must be between 5 and 200")]
        public string Description { get; set; }
        [Required(ErrorMessage = "DurationDays is Required")]
        [Range (1,365,ErrorMessage ="DurationDays Must Be Between 1 and 365")]
        [Display(Name ="Duration (Days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is Required")]
        [Range(0.01, 10000000, ErrorMessage = "Price must be Greater than 0")]
        [Display(Name ="Price [EGP]")]
        public decimal Price { get; set;  }


    }
}
