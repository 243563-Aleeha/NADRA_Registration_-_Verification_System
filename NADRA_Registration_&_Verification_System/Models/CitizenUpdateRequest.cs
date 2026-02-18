using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NADRA.Api.Models
{
    public class CitizenUpdateRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public int CitizenId { get; set; }

        [ForeignKey("CitizenId")]
        public Citizen Citizen { get; set; }

        [Required]
        public int RequestedByDepartmentId { get; set; }

        [ForeignKey("RequestedByDepartmentId")]
        public Department Department { get; set; }

        [Required]
        public string? RequestedField { get; set; }
        // Address, MaritalStatus, etc.

        [Required]
        public string? OldValue { get; set; }

        [Required]
        public string? NewValue { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";
        // Pending / Approved / Rejected

        public DateTime RequestedDate { get; set; } = DateTime.Now;
    }
}
