using System.ComponentModel.DataAnnotations;

namespace EmployeeRESTAPI.Models
{
    public class EmployeeModel
    {
        [Key]
        public int EmpID { get; set; }
        public string FName { get; set; } = string.Empty;
        public string MName { get; set; } = string.Empty;
        public string LName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int DeptID { get; set; }
        public string City { get; set; } = string.Empty;
        public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string CreatedBy { get; set; } = string.Empty;
        public DateOnly UpdatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string UpdatedBy { get; set; } = string.Empty;
        public int IsActive { get; set; } 
    }
}
