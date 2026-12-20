using Gym__Mangement_System.Entities;
using System.ComponentModel.DataAnnotations;

namespace Gym__Mangement_System.ViewModel.Members;

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Name is Required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name Lenght must be between 2 and 50")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage ="Name can only contain letters and spaces")]
    public string Name { get; set; }

    [Required(ErrorMessage ="Phone is Required")]
    [RegularExpression(@"^(011|010|012|015)\d{8}$", ErrorMessage ="Phone number must be valid ")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; }

    [Required (ErrorMessage ="Email is Required")]
    [StringLength(100, ErrorMessage ="Email can't be longer than 100 characters")]
    [EmailAddress(ErrorMessage ="Invalid email format")]
    [DataType(DataType.EmailAddress)]

    public string Email { get; set; }

    [Required(ErrorMessage ="Gender is Required")]
    [EnumDataType(typeof(Gender), ErrorMessage ="Gender is Required")]
    public Gender Gender { get; set; }

    [Required(ErrorMessage ="Date of Birth is Requird")]
    [DataType(dataType: DataType.Date)]
    [Display(Name="Date of Birth")]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = " Building Number is Requird")]
    [Range(1,9000, ErrorMessage ="Building Number must between 1 and 9000")]
    [Display(Name="Building NO.")]
    public int BuildingNumber { get; set; }


    [Required(ErrorMessage = "Street is Requird")]
    [StringLength(150,MinimumLength =2, ErrorMessage ="Street must be between 2 and 150 character")]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage ="Street can only contain letters,numbers, Spaces ")]
    public string Street { get; set; }


    [Required(ErrorMessage = "City is Requird")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 character")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters, Spaces ")]

    public string City { get; set; }
}
