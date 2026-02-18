using System;
using System.ComponentModel.DataAnnotations;

namespace NADRA.Api.DTOs
{
    public class CitizenCreateDto
    {
        [Required]
        public string? FullName { get; set; }

        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$",
            ErrorMessage = "CNIC format must be 12345-1234567-1")]
        public string? CNIC { get; set; }

        [Required]
        public string? FatherName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string? Gender { get; set; }

        [Required]
        public string? Address { get; set; }

        [Required]
        public string? MaritalStatus { get; set; }
    }
}
