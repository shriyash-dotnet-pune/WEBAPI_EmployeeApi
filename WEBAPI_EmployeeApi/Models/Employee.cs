using System.ComponentModel.DataAnnotations;

namespace WEBAPI_EmployeeApi.Models
{
    public class Employee
    {
        [Required(ErrorMessage ="Id is required")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Name must be 3 to 30 characters")]
        public string Name { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty ;
        [Required(ErrorMessage = "Mobile no is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile No must be of 10 digits")]
        public string MobileNo { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid Email Id")]
        public string Email { get; set; } = string.Empty;
    }
}
