using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Application.DTOs;

public class CreatePropertyDto
{
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
    public decimal Price { get; set; }
    
    [Required]
    [StringLength(50)]
    public string CodeInternal { get; set; } = string.Empty;
    
    [Required]
    [Range(1800, 3000, ErrorMessage = "Year must be between 1800 and 3000")]
    public int Year { get; set; }
    
    [Required]
    public int IdOwner { get; set; }
}