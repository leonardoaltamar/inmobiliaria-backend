using System.ComponentModel.DataAnnotations;

namespace inmobiliaria_backend.Domain.Entities;

public class Owner
{
    public int IdOwner { get; set; }
    
    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Photo { get; set; }
    
    public DateTime Birthday { get; set; }
    
    // Navigation property
    public virtual ICollection<Property> Properties { get; set; } = new List<Property>();
}