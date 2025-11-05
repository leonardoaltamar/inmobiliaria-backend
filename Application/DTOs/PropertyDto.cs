namespace inmobiliaria_backend.Application.DTOs;

public class PropertyDto
{
    public int IdProperty { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = string.Empty;
    public int Year { get; set; }
    public int IdOwner { get; set; }
    public OwnerDto? Owner { get; set; }
    public PropertyImageDto? MainImage { get; set; }
    public List<PropertyImageDto> PropertyImages { get; set; } = new();
    public List<PropertyTraceDto> PropertyTraces { get; set; } = new();
}