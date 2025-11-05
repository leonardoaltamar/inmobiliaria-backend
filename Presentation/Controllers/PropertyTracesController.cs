using AutoMapper;
using inmobiliaria_backend.Application.DTOs;
using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace inmobiliaria_backend.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertyTracesController : ControllerBase
{
    private readonly IPropertyTraceRepository _traceRepository;
    private readonly IMapper _mapper;
    
    public PropertyTracesController(IPropertyTraceRepository traceRepository, IMapper mapper)
    {
        _traceRepository = traceRepository;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Get traces by property ID
    /// </summary>
    [HttpGet("property/{propertyId}")]
    public async Task<ActionResult<IEnumerable<PropertyTraceDto>>> GetTracesByProperty(int propertyId)
    {
        try
        {
            var traces = await _traceRepository.GetByPropertyIdAsync(propertyId);
            var traceDtos = _mapper.Map<IEnumerable<PropertyTraceDto>>(traces);
            return Ok(traceDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving property traces", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Get a specific trace by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyTraceDto>> GetTrace(int id)
    {
        try
        {
            var trace = await _traceRepository.GetByIdAsync(id);
            
            if (trace == null)
                return NotFound(new { message = "Property trace not found" });
                
            var traceDto = _mapper.Map<PropertyTraceDto>(trace);
            return Ok(traceDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving property trace", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Create a new property trace
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PropertyTraceDto>> CreateTrace([FromBody] CreatePropertyTraceDto createTraceDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var trace = _mapper.Map<PropertyTrace>(createTraceDto);
            var createdTrace = await _traceRepository.CreateAsync(trace);
            var traceDto = _mapper.Map<PropertyTraceDto>(createdTrace);
            
            return CreatedAtAction(nameof(GetTrace), new { id = traceDto.IdPropertyTrace }, traceDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error creating property trace", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Update an existing property trace
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<PropertyTraceDto>> UpdateTrace(int id, [FromBody] CreatePropertyTraceDto updateTraceDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var trace = _mapper.Map<PropertyTrace>(updateTraceDto);
            trace.IdPropertyTrace = id;
            
            var updatedTrace = await _traceRepository.UpdateAsync(trace);
            
            if (updatedTrace == null)
                return NotFound(new { message = "Property trace not found" });
                
            var traceDto = _mapper.Map<PropertyTraceDto>(updatedTrace);
            return Ok(traceDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating property trace", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Delete a property trace
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTrace(int id)
    {
        try
        {
            var result = await _traceRepository.DeleteAsync(id);
            
            if (!result)
                return NotFound(new { message = "Property trace not found" });
                
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error deleting property trace", error = ex.Message });
        }
    }
}