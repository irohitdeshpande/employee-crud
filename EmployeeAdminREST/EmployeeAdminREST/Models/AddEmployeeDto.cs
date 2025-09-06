using System.ComponentModel.DataAnnotations;

namespace EmployeeAdminREST.Models
{
    public class AddEmployeeDto
    {
        [Key]
        public int EmpID { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        public string FName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Middle name is required.")]
        public string MName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        public string LName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required.")]
        [RegularExpression("M|F", ErrorMessage = "Gender must be 'M' or 'F'.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Department ID must be a positive number.")]
        public int DeptID { get; set; }

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = string.Empty;

        // These fields should be handled server-side, not input by client
        //public DateTime CreatedAt { get; set; } = DateTime.Now;
        //public string CreatedBy { get; set; } = "Admin";
        //public DateTime UpdatedAt { get; set; } = DateTime.Now;
        //public string UpdatedBy { get; set; } = "Admin";
        
        public bool IsActive { get; set; } 
    }
}
