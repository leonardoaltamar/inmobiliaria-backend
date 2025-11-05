using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Domain.Entities;

public class Property
{
    public int IdProperty { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [Required]
    public decimal Price { get; set; }
    
    [Required]
    [StringLength(50)]
    public string CodeInternal { get; set; } = string.Empty;
    
    [Required]
    public int Year { get; set; }
    
    [Required]
    public int IdOwner { get; set; }
    
    // Navigation properties
    public virtual Owner Owner { get; set; } = null!;
    public virtual ICollection<PropertyImage> PropertyImages { get; set; } = new List<PropertyImage>();
    public virtual ICollection<PropertyTrace> PropertyTraces { get; set; } = new List<PropertyTrace>();
}