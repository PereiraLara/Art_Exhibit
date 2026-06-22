using Microsoft.AspNetCore.Mvc;
using PAC.Back_end.Application.DTOs;
using PAC.Back_end.Application.DTOs.Oeuvre;
using PAC.Back_end.Application.DTOs.User;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OeuvreController : ControllerBase
{
    private readonly IOeuvreService _service;
    public OeuvreController(IOeuvreService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        return Ok(await _service.GetAllOeuvresAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OeuvreDTO>> GetByIdAsync(int id)
    {
        var Oeuvre = await _service.GetOeuvreByIdAsync(id);
        if (Oeuvre == null)
            return NotFound();
        return Ok(Oeuvre);
    }


    [HttpPost]
    public async Task<IActionResult> Post(CreateOeuvreDTO OeuvreDto)
    {
        try
        {
            var oeuvre = await _service.AddOeuvreAsync(OeuvreDto);
            return Ok(oeuvre);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] UpdateOeuvreDTO oeuvreDto)
    {
        if (id != oeuvreDto.Id)
            return BadRequest();

        await _service.UpdateOeuvreAsync(oeuvreDto);
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteOeuvreAsync(id);
        return NoContent();
    }
}
