using CodeFirstAnnotations.DTOs;
using CodeFirstAnnotations.Exceptions;
using CodeFirstAnnotations.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstAnnotations.Controllers;

[ApiController]
[Route("api/pcs")]
public class PCsController : ControllerBase
{
    private readonly IDbService _dbService;

    public PCsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPcs()
    {
        var pcs = await _dbService.GetPcsAsync();

        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPcComponents(int id)
    {
        try
        {
            var components = await _dbService.GetPcComponentsAsync(id);
            return Ok(components);
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc(CreatePcDto dto)
    {
        var createdPc = await _dbService.CreatePcAsync(dto);

        return Created($"api/pcs/{createdPc.Id}", createdPc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc(int id, UpdatePcDto dto)
    {
        try
        {
            await _dbService.UpdatePcAsync(id, dto);
            return Ok();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        try
        {
            await _dbService.DeletePcAsync(id);
            return NoContent();
        }
        catch (NotFoundException exception)
        {
            return NotFound(exception.Message);
        }
    }
}