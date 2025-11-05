using inmobiliaria_backend.Domain.Entities;

namespace inmobiliaria_backend.Application.Interfaces;

public interface IPropertyTraceRepository
{
    Task<IEnumerable<PropertyTrace>> GetByPropertyIdAsync(int idProperty);
    Task<PropertyTrace?> GetByIdAsync(int idPropertyTrace);
    Task<PropertyTrace> CreateAsync(PropertyTrace trace);
    Task<PropertyTrace?> UpdateAsync(PropertyTrace trace);
    Task<bool> DeleteAsync(int idPropertyTrace);
}