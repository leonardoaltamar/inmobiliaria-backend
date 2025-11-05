using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using inmobiliaria_backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace inmobiliaria_backend.Infrastructure.Repositories;

public class PropertyTraceRepository : IPropertyTraceRepository
{
    private readonly ApplicationDbContext _context;
    
    public PropertyTraceRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<PropertyTrace>> GetByPropertyIdAsync(int idProperty)
    {
        return await _context.PropertyTraces
            .Where(pt => pt.IdProperty == idProperty)
            .OrderByDescending(pt => pt.DateSale)
            .ToListAsync();
    }
    
    public async Task<PropertyTrace?> GetByIdAsync(int idPropertyTrace)
    {
        return await _context.PropertyTraces.FindAsync(idPropertyTrace);
    }
    
    public async Task<PropertyTrace> CreateAsync(PropertyTrace trace)
    {
        _context.PropertyTraces.Add(trace);
        await _context.SaveChangesAsync();
        return trace;
    }
    
    public async Task<PropertyTrace?> UpdateAsync(PropertyTrace trace)
    {
        var existingTrace = await _context.PropertyTraces.FindAsync(trace.IdPropertyTrace);
        if (existingTrace == null)
            return null;
            
        _context.Entry(existingTrace).CurrentValues.SetValues(trace);
        await _context.SaveChangesAsync();
        return existingTrace;
    }
    
    public async Task<bool> DeleteAsync(int idPropertyTrace)
    {
        var trace = await _context.PropertyTraces.FindAsync(idPropertyTrace);
        if (trace == null)
            return false;
            
        _context.PropertyTraces.Remove(trace);
        await _context.SaveChangesAsync();
        return true;
    }
}