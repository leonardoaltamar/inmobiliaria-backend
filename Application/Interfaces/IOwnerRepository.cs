using inmobiliaria_backend.Domain.Entities;

namespace inmobiliaria_backend.Application.Interfaces;

public interface IOwnerRepository
{
    Task<IEnumerable<Owner>> GetAllAsync();
    Task<Owner?> GetByIdAsync(int idOwner);
    Task<Owner> CreateAsync(Owner owner);
    Task<Owner?> UpdateAsync(Owner owner);
    Task<bool> DeleteAsync(int idOwner);
}