using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Application.DTOs;

public class CreatePropertyTraceDto
{
    [Required]
    public DateTime DateSale { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Value must be a positive number")]
    public decimal Value { get; set; }
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Tax must be a positive number")]
    public decimal Tax { get; set; }
    
    [Required]
    public int IdProperty { get; set; }
}