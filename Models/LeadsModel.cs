using System.ComponentModel.DataAnnotations;

namespace NetDesafio.API.Models
{
    public class LeadsModel
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ContactFirstName { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; } = DateTime.Now;
        
        [MaxLength(200)]
        public string? Suburb { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        public decimal Price { get; set; }

        public string ContactFullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string ContactEmail { get; set; } = string.Empty;
        
        public bool? Status { get; set; } = null;
    }
}
