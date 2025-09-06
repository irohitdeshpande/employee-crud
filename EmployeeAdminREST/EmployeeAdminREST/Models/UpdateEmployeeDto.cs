using System.ComponentModel.DataAnnotations;

namespace EmployeeAdminREST.Models
{
    public class UpdateEmployeeDto
    {
        [Required]
        public string FName { get; set; } = string.Empty;
        public string MName { get; set; } = string.Empty;
        [Required]
        public string LName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DeptID { get; set; }
        public string City { get; set; } = string.Empty;

        //public DateTime CreatedAt { get; set; } = DateTime.Now;
        //public string CreatedBy { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string UpdatedBy { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
