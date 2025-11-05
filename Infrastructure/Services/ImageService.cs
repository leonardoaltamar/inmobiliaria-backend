using inmobiliaria_backend.Application.Interfaces;

namespace inmobiliaria_backend.Infrastructure.Services;

public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ImageService> _logger;
    
    public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
    {
        _environment = environment;
        _logger = logger;
    }
    
    public async Task<string> SaveImageAsync(IFormFile imageFile, string folder = "properties")
    {
        try
        {
            if (imageFile == null || imageFile.Length == 0)
                throw new ArgumentException("Invalid image file");
            
            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(fileExtension))
                throw new ArgumentException("Invalid file type. Only image files are allowed.");
            
            // Create folder if it doesn't exist
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            
            // Generate unique filename
            var fileName = Guid.NewGuid().ToString() + fileExtension;
            var filePath = Path.Combine(uploadsFolder, fileName);
            
            // Save file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }
            
            // Return relative URL
            return $"/uploads/{folder}/{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving image file");
            throw;
        }
    }
    
    public async Task<bool> DeleteImageAsync(string imageUrl)
    {
        try
        {
            if (string.IsNullOrEmpty(imageUrl))
                return false;
            
            // Convert URL to physical path
            var relativePath = imageUrl.TrimStart('/');
            var filePath = Path.Combine(_environment.WebRootPath, relativePath);
            
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
                return true;
            }
            
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image file: {ImageUrl}", imageUrl);
            return false;
        }
    }
    
    public async Task<List<string>> SaveMultipleImagesAsync(IFormFileCollection imageFiles, string folder = "properties")
    {
        var imageUrls = new List<string>();
        
        foreach (var imageFile in imageFiles)
        {
            try
            {
                var imageUrl = await SaveImageAsync(imageFile, folder);
                imageUrls.Add(imageUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving image file: {FileName}", imageFile.FileName);
                // Continue with other files even if one fails
            }
        }
        
        return imageUrls;
    }
}