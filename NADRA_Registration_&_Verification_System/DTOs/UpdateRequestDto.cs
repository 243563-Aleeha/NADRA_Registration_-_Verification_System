using System.ComponentModel.DataAnnotations;

namespace NADRA.Api.DTOs
{
    public class UpdateRequestDto
    {
        [Required]
        public int CitizenId { get; set; }

        [Required]
        public string? RequestedField { get; set; }
        // Address, MaritalStatus

        [Required]
        public string? NewValue { get; set; }
    }
}
