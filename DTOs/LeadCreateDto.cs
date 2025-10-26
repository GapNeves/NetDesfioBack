using System.ComponentModel.DataAnnotations;

namespace NetDesafio.API.DTOs
{
    public class LeadCreateDto
    {
        [Required(ErrorMessage = "Nome de contato é obrigatório")]
        [MaxLength(100, ErrorMessage = "Nome de contato não pode exceder 100 caracteres")]
        public string ContactFirstName { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Subúrbio não pode exceder 200 caracteres")]
        public string? Suburb { get; set; }

        [Required(ErrorMessage = "Categoria é obrigatória")]
        [MaxLength(100, ErrorMessage = "Categoria não pode exceder 100 caracteres")]
        public string Category { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Descrição não pode exceder 200 caracteres")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Preço é obrigatório")]
        [Range(0, double.MaxValue, ErrorMessage = "Preço deve ser maior ou igual a zero")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Nome completo é obrigatório")]
        [MaxLength(200, ErrorMessage = "Nome completo não pode exceder 200 caracteres")]
        public string ContactFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Número de telefone é obrigatório")]
        [MaxLength(20, ErrorMessage = "Número de telefone não pode exceder 20 caracteres")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório")]
        [MaxLength(100, ErrorMessage = "Email não pode exceder 100 caracteres")]
        [EmailAddress(ErrorMessage = "Email deve ter um formato válido")]
        public string ContactEmail { get; set; } = string.Empty;

        public bool? Status { get; set; } = null;
    }
}
