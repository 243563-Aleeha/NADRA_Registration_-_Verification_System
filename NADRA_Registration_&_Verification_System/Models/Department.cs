using System.ComponentModel.DataAnnotations;

namespace NADRA.Api.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string? DepartmentName { get; set; }
        // Union Council / Bank / Police

        [Required]
        public string? DepartmentType { get; set; }
        // Government / Financial / Law Enforcement

        public bool IsActive { get; set; } = true;
    }
}
