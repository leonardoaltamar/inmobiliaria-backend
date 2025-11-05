using AutoMapper;
using inmobiliaria_backend.Application.DTOs;
using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace inmobiliaria_backend.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IMapper _mapper;

    public PropertiesController(IPropertyRepository propertyRepository, IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Get all properties with optional filters
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PropertyDto>>> GetProperties(
        [FromQuery] int? idOwner = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] int? year = null,
        [FromQuery] string? name = null)
    {
        try
        {
            var properties = await _propertyRepository.GetByFiltersAsync(
                idOwner, minPrice, maxPrice, year, name);
            var propertyDtos = _mapper.Map<IEnumerable<PropertyDto>>(properties);
            return Ok(propertyDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving properties", error = ex.Message });
        }
    }

    /// <summary>
    /// Get a specific property by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyDto>> GetProperty(int id)
    {
        try
        {
            var property = await _propertyRepository.GetByIdAsync(id);

            if (property == null)
                return NotFound(new { message = "Property not found" });

            var propertyDto = _mapper.Map<PropertyDto>(property);
            return Ok(propertyDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving property", error = ex.Message });
        }
    }

    /// <summary>
    /// Get properties by owner ID
    /// </summary>
    [HttpGet("owner/{ownerId}")]
    public async Task<ActionResult<IEnumerable<PropertyDto>>> GetPropertiesByOwner(int ownerId)
    {
        try
        {
            var properties = await _propertyRepository.GetByOwnerIdAsync(ownerId);
            var propertyDtos = _mapper.Map<IEnumerable<PropertyDto>>(properties);
            return Ok(propertyDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving properties", error = ex.Message });
        }
    }

    /// <summary>
    /// Search properties by name (partial matches)
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<PropertyDto>>> SearchProperties([FromQuery] string query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { message = "Search query cannot be empty" });

            var properties = await _propertyRepository.SearchByNameAsync(query);
            var propertyDtos = _mapper.Map<IEnumerable<PropertyDto>>(properties);
            return Ok(propertyDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error searching properties", error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new property
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PropertyDto>> CreateProperty([FromBody] CreatePropertyDto createPropertyDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var property = _mapper.Map<Property>(createPropertyDto);
            var createdProperty = await _propertyRepository.CreateAsync(property);
            var propertyDto = _mapper.Map<PropertyDto>(createdProperty);

            return CreatedAtAction(nameof(GetProperty), new { id = propertyDto.IdProperty }, propertyDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error creating property", error = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing property
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<PropertyDto>> UpdateProperty(int id, [FromBody] UpdatePropertyDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var property = _mapper.Map<Property>(updateDto);
            property.IdProperty = id;

            var updatedProperty = await _propertyRepository.UpdateAsync(property);

            if (updatedProperty == null)
                return NotFound(new { message = "Property not found" });

            var propertyDto = _mapper.Map<PropertyDto>(updatedProperty);
            return Ok(propertyDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating property", error = ex.Message });
        }
    }

    /// <summary>
    /// Delete a property
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProperty(int id)
    {
        try
        {
            var result = await _propertyRepository.DeleteAsync(id);

            if (!result)
                return NotFound(new { message = "Property not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error deleting property", error = ex.Message });
        }
    }
}