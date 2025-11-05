using inmobiliaria_backend.Domain.Entities;

namespace inmobiliaria_backend.Application.Interfaces;

public interface IPropertyRepository
{
    Task<IEnumerable<Property>> GetAllAsync();
    Task<Property?> GetByIdAsync(int idProperty);
    Task<Property> CreateAsync(Property property);
    Task<Property?> UpdateAsync(Property property);
    Task<bool> DeleteAsync(int idProperty);
    Task<IEnumerable<Property>> GetByOwnerIdAsync(int idOwner);
    Task<IEnumerable<Property>> GetByFiltersAsync(
        int? idOwner = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? year = null,
        string? name = null);
    Task<IEnumerable<Property>> SearchByNameAsync(string searchTerm);
}