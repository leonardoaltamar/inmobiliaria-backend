using AutoMapper;
using inmobiliaria_backend.Application.DTOs;
using inmobiliaria_backend.Application.Interfaces;
using inmobiliaria_backend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace inmobiliaria_backend.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerRepository _ownerRepository;
    private readonly IMapper _mapper;
    
    public OwnersController(IOwnerRepository ownerRepository, IMapper mapper)
    {
        _ownerRepository = ownerRepository;
        _mapper = mapper;
    }
    
    /// <summary>
    /// Get all owners
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OwnerDto>>> GetOwners()
    {
        try
        {
            var owners = await _ownerRepository.GetAllAsync();
            var ownerDtos = _mapper.Map<IEnumerable<OwnerDto>>(owners);
            return Ok(ownerDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving owners", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Get a specific owner by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<OwnerDto>> GetOwner(int id)
    {
        try
        {
            var owner = await _ownerRepository.GetByIdAsync(id);
            
            if (owner == null)
                return NotFound(new { message = "Owner not found" });
                
            var ownerDto = _mapper.Map<OwnerDto>(owner);
            return Ok(ownerDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving owner", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Create a new owner
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OwnerDto>> CreateOwner([FromBody] CreateOwnerDto createOwnerDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var owner = _mapper.Map<Owner>(createOwnerDto);
            var createdOwner = await _ownerRepository.CreateAsync(owner);
            var ownerDto = _mapper.Map<OwnerDto>(createdOwner);
            
            return CreatedAtAction(nameof(GetOwner), new { id = ownerDto.IdOwner }, ownerDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error creating owner", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Update an existing owner
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<OwnerDto>> UpdateOwner(int id, [FromBody] CreateOwnerDto updateOwnerDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var owner = _mapper.Map<Owner>(updateOwnerDto);
            owner.IdOwner = id;
            
            var updatedOwner = await _ownerRepository.UpdateAsync(owner);
            
            if (updatedOwner == null)
                return NotFound(new { message = "Owner not found" });
                
            var ownerDto = _mapper.Map<OwnerDto>(updatedOwner);
            return Ok(ownerDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error updating owner", error = ex.Message });
        }
    }
    
    /// <summary>
    /// Delete an owner
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteOwner(int id)
    {
        try
        {
            var result = await _ownerRepository.DeleteAsync(id);
            
            if (!result)
                return NotFound(new { message = "Owner not found" });
                
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error deleting owner", error = ex.Message });
        }
    }
}