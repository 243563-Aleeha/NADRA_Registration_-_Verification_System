using System;
using System.ComponentModel.DataAnnotations;

namespace NADRA.Api.Models
{
    public class Citizen
    {
        [Key]
        public int CitizenId { get; set; }

        [Required]
        public string? FullName { get; set; }

        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$",
            ErrorMessage = "CNIC format must be 12345-1234567-1")]
        public string? CNIC { get; set; }   // Immutable

        [Required]
        public string? FatherName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string? Gender { get; set; }   // Male / Female / Other

        [Required]
        public string? Address { get; set; }

        [Required]
        public string? MaritalStatus { get; set; } // Single / Married

        public string Nationality { get; set; } = "Pakistani";

        public bool IsAlive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
