using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using inmobiliaria_backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace inmobiliaria_backend.Infrastructure.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly ApplicationDbContext _context;
    
    public OwnerRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<Owner>> GetAllAsync()
    {
        return await _context.Owners.ToListAsync();
    }
    
    public async Task<Owner?> GetByIdAsync(int idOwner)
    {
        return await _context.Owners
            .FirstOrDefaultAsync(o => o.IdOwner == idOwner);
    }
    
    public async Task<Owner> CreateAsync(Owner owner)
    {
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();
        return owner;
    }
    
    public async Task<Owner?> UpdateAsync(Owner owner)
    {
        var existingOwner = await _context.Owners.FindAsync(owner.IdOwner);
        if (existingOwner == null)
            return null;
            
        _context.Entry(existingOwner).CurrentValues.SetValues(owner);
        await _context.SaveChangesAsync();
        return existingOwner;
    }
    
    public async Task<bool> DeleteAsync(int idOwner)
    {
        var owner = await _context.Owners.FindAsync(idOwner);
        if (owner == null)
            return false;
            
        _context.Owners.Remove(owner);
        await _context.SaveChangesAsync();
        return true;
    }
}