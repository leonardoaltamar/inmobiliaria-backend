using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Domain.Entities;

public class PropertyTrace
{
    public int IdPropertyTrace { get; set; }
    
    [Required]
    public DateTime DateSale { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public decimal Value { get; set; }
    
    [Required]
    public decimal Tax { get; set; }
    
    [Required]
    public int IdProperty { get; set; }
    
    // Navigation property
    public virtual Property Property { get; set; } = null!;
}