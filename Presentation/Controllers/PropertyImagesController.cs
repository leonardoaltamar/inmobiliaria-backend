using AutoMapper;
using inmobiliaria_backend.Application.DTOs;
using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace inmobiliaria_backend.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertyImagesController : ControllerBase
{
    private readonly IPropertyImageRepository _imageRepository;
    private readonly IImageService _imageService;
    private readonly IMapper _mapper;
    
    public PropertyImagesController(
        IPropertyImageRepository imageRepository, 
        IImageService imageService,
        IMapper mapper)
    {
        _imageRepository = imageRepository;
        _imageService = imageService;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Get images by property ID
    /// </summary>
    [HttpGet("property/{propertyId}")]
    public async Task<ActionResult<IEnumerable<PropertyImageDto>>> GetImagesByProperty(int propertyId)
    {
        try
        {
            var images = await _imageRepository.GetByPropertyIdAsync(propertyId);
            var imageDtos = _mapper.Map<IEnumerable<PropertyImageDto>>(images);
            return Ok(imageDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving property images", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Get a specific image by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyImageDto>> GetImage(int id)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            
            if (image == null)
                return NotFound(new { message = "Property image not found" });
                
            var imageDto = _mapper.Map<PropertyImageDto>(image);
            return Ok(imageDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving property image", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Upload a new image for a property
    /// </summary>
    [HttpPost("property/{propertyId}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PropertyImageDto>> UploadImage(int propertyId, [FromForm] IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file provided" });
            
            var imageUrl = await _imageService.SaveImageAsync(file);
            
            var propertyImage = new PropertyImage
            {
                IdProperty = propertyId,
                File = imageUrl,
                Enabled = true
            };
            
            var createdImage = await _imageRepository.CreateAsync(propertyImage);
            var imageDto = _mapper.Map<PropertyImageDto>(createdImage);
            
            return CreatedAtAction(nameof(GetImage), new { id = imageDto.IdPropertyImage }, imageDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error uploading image", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Update image enabled status
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<PropertyImageDto>> UpdateImage(int id, [FromBody] bool enabled)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            if (image == null)
                return NotFound(new { message = "Property image not found" });
            
            image.Enabled = enabled;
            var updatedImage = await _imageRepository.UpdateAsync(image);
            
            var imageDto = _mapper.Map<PropertyImageDto>(updatedImage);
            return Ok(imageDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating image", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Delete an image
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteImage(int id)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            if (image == null)
                return NotFound(new { message = "Property image not found" });
            
            // Delete physical file
            await _imageService.DeleteImageAsync(image.File);
            
            // Delete database record
            var result = await _imageRepository.DeleteAsync(id);
            
            if (!result)
                return NotFound(new { message = "Property image not found" });
                
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error deleting image", error = ex.Message });
        }
    }
}