using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using inmobiliaria_backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace inmobiliaria_backend.Infrastructure.Repositories;

public class PropertyImageRepository : IPropertyImageRepository
{
    private readonly ApplicationDbContext _context;
    
    public PropertyImageRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IEnumerable<PropertyImage>> GetByPropertyIdAsync(int idProperty)
    {
        return await _context.PropertyImages
            .Where(img => img.IdProperty == idProperty)
            .ToListAsync();
    }
    
    public async Task<PropertyImage?> GetByIdAsync(int idPropertyImage)
    {
        return await _context.PropertyImages.FindAsync(idPropertyImage);
    }
    
    public async Task<PropertyImage> CreateAsync(PropertyImage image)
    {
        _context.PropertyImages.Add(image);
        await _context.SaveChangesAsync();
        return image;
    }
    
    public async Task<PropertyImage?> UpdateAsync(PropertyImage image)
    {
        var existingImage = await _context.PropertyImages.FindAsync(image.IdPropertyImage);
        if (existingImage == null)
            return null;
            
        _context.Entry(existingImage).CurrentValues.SetValues(image);
        await _context.SaveChangesAsync();
        return existingImage;
    }
    
    public async Task<bool> DeleteAsync(int idPropertyImage)
    {
        var image = await _context.PropertyImages.FindAsync(idPropertyImage);
        if (image == null)
            return false;
            
        _context.PropertyImages.Remove(image);
        await _context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> DeleteByPropertyIdAsync(int idProperty)
    {
        var images = await _context.PropertyImages
            .Where(img => img.IdProperty == idProperty)
            .ToListAsync();
            
        if (!images.Any())
            return true;
            
        _context.PropertyImages.RemoveRange(images);
        await _context.SaveChangesAsync();
        return true;
    }
}