using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using inmobiliaria_backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace inmobiliaria_backend.Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly ApplicationDbContext _context;

    public PropertyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Property>> GetAllAsync()
    {
        return await _context.Properties
            .Include(p => p.PropertyImages)
            .Include(p => p.PropertyTraces)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<Property?> GetByIdAsync(int idProperty)
    {
        return await _context.Properties
            .Include(p => p.PropertyImages)
            .Include(p => p.PropertyTraces)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.IdProperty == idProperty);
    }

    public async Task<Property> CreateAsync(Property property)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();
        return property;
    }

    public async Task<Property?> UpdateAsync(Property property)
    {
        var existingProperty = await _context.Properties.FindAsync(property.IdProperty);
        if (existingProperty == null)
            return null;

        _context.Entry(existingProperty).CurrentValues.SetValues(property);
        await _context.SaveChangesAsync();
        return existingProperty;
    }

    public async Task<bool> DeleteAsync(int idProperty)
    {
        var property = await _context.Properties.FindAsync(idProperty);
        if (property == null)
            return false;

        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Property>> GetByOwnerIdAsync(int idOwner)
    {
        return await _context.Properties
            .Where(p => p.IdOwner == idOwner)
            .ToListAsync();
    }

    public async Task<IEnumerable<Property>> GetByFiltersAsync(
        int? idOwner = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int? year = null,
        string? name = null)
    {
        var query = _context.Properties
            .Include(p => p.PropertyImages)
            .Include(p => p.PropertyTraces)
            .AsSplitQuery()
            .AsQueryable();

        if (idOwner.HasValue)
            query = query.Where(p => p.IdOwner == idOwner.Value);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (year.HasValue)
            query = query.Where(p => p.Year == year.Value);

        if (!string.IsNullOrEmpty(name))
            query = query.Where(p => p.Name.Contains(name));

        return await query.ToListAsync();
    }
    
    public async Task<IEnumerable<Property>> SearchByNameAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<Property>();
            
        var lowercaseSearchTerm = searchTerm.ToLower();
        
        return await _context.Properties
            .Include(p => p.PropertyImages)
            .Include(p => p.PropertyTraces)
            .AsSplitQuery()
            .Where(p => p.Name.ToLower().Contains(lowercaseSearchTerm) || 
                       p.Address.ToLower().Contains(lowercaseSearchTerm) ||
                       p.CodeInternal.ToLower().Contains(lowercaseSearchTerm))
            .ToListAsync();
    }
}