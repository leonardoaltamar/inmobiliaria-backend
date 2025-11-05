namespace inmobiliaria_backend.Application.Interfaces;

public interface IImageService
{
    Task<string> SaveImageAsync(IFormFile imageFile, string folder = "properties");
    Task<bool> DeleteImageAsync(string imageUrl);
    Task<List<string>> SaveMultipleImagesAsync(IFormFileCollection imageFiles, string folder = "properties");
}