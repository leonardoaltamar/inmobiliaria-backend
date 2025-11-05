using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Application.DTOs;

public class CreateOwnerDto
{
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Photo { get; set; }
    
    [Required]
    public DateTime Birthday { get; set; }
}