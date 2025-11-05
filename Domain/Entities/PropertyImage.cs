using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Domain.Entities;

public class PropertyImage
{
    public int IdPropertyImage { get; set; }
    
    [Required]
    public int IdProperty { get; set; }
    
    [Required]
    [StringLength(500)]
    public string File { get; set; } = string.Empty;
    
    [Required]
    public bool Enabled { get; set; } = true;
    
    // Navigation property
    public virtual Property Property { get; set; } = null!;
}