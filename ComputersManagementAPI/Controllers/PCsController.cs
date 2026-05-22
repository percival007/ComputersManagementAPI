using System.ComponentModel.DataAnnotations;
using ComputersManagementAPI.DTOs;
using ComputersManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputersManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController : ControllerBase
{
    private readonly IPCsService _pcsService;

    public PCsController(IPCsService pcsService)
    {
        _pcsService = pcsService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PCResponseDto>))]
    public async Task<IActionResult> FindAll()
    {
        var computers = await _pcsService.GetAllAsync();
        return Ok(computers);
    }

    [HttpGet("{id:int}/components")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PCDetailsResponseDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComponentsByPcId(
        [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Identyfikator ID musi być liczbą dodatnią.")]
        int id)
    {
        var pcDetails = await _pcsService.GetDetailsByIdAsync(id);

        if (pcDetails == null)
        {
            return NotFound(new { Message = $"Komputer o identyfikatorze ID: {id} nie istnieje." });
        }

        return Ok(pcDetails);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PCResponseDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePC([FromBody] CreatePCRequestDto request)
    {
        if (await _pcsService.ExistsByNameAsync(request.Name))
        {
            return BadRequest(new { Message = $"Komputer o nazwie '{request.Name}' już istnieje w bazie danych." });
        }

        var response = await _pcsService.CreateAsync(request);
        
        return CreatedAtAction(nameof(FindAll), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePC(
        [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Identyfikator ID musi być liczbą dodatnią.")]
        int id,
        [FromBody] UpdatePCRequestDto request)
    {
        if (await _pcsService.ExistsByNameAsync(request.Name, id))
        {
            return BadRequest(new { Message = $"Nazwa '{request.Name}' jest już zajęta przez inny komputer." });
        }

        var isUpdated = await _pcsService.UpdateAsync(id, request);

        if (!isUpdated)
        {
            return NotFound(new { Message = $"Nie znaleziono komputera o identyfikatorze ID: {id}" });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePC(
        [FromRoute] [Range(1, int.MaxValue, ErrorMessage = "Identyfikator ID musi być liczbą dodatnią.")]
        int id)
    {
        var isDeleted = await _pcsService.DeleteAsync(id);

        if (!isDeleted)
        {
            return NotFound(new { Message = $"Nie znaleziono komputera o identyfikatorze ID: {id}" });
        }

        return NoContent();
    }
    
}