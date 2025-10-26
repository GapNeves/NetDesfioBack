using System.ComponentModel.DataAnnotations;

namespace NetDesafio.API.DTOs
{
    public class LeadUpdateDto
    {
        [MaxLength(100)]
        public string? ContactFirstName { get; set; }

        [MaxLength(200)]
        public string? Suburb { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        public decimal? Price { get; set; }

        [MaxLength(200)]
        public string? ContactFullName { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string? ContactEmail { get; set; }

        public bool? Status { get; set; }
    }
}
