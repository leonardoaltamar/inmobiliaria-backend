using inmobiliaria_backend.Domain.Entities;

namespace inmobiliaria_backend.Application.Interfaces;

public interface IPropertyImageRepository
{
    Task<IEnumerable<PropertyImage>> GetByPropertyIdAsync(int idProperty);
    Task<PropertyImage?> GetByIdAsync(int idPropertyImage);
    Task<PropertyImage> CreateAsync(PropertyImage image);
    Task<bool> DeleteAsync(int idPropertyImage);
    Task<bool> DeleteByPropertyIdAsync(int idProperty);
    Task<PropertyImage?> UpdateAsync(PropertyImage image);
}