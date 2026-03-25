using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PAC.Back_end.Application.DTOs.Vente;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VenteController : ControllerBase
{
    private readonly IVenteService _service;
    public VenteController(IVenteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        return Ok(await _service.GetAllVentesAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VenteDTO>> GetByIdAsync(int id)
    {
        var vente = await _service.GetVenteByIdAsync(id);
        if (vente == null)
            return NotFound();
        return Ok(vente);
    }


    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<VenteDTO>>> GetByUserIdAsync(int userId)
    {
        var ventes = await _service.GetVenteByUserIdAsync(userId);
        if (ventes == null)
            return NotFound();
        return Ok(ventes);
    }



    [HttpGet("oeuvre/{oeuvreId}")]
    public async Task<ActionResult<IEnumerable<VenteDTO>>> GetByOeuvreIdAsync(int oeuvreId)
    {
        var ventes = await _service.GetVenteByOeuvreIdAsync(oeuvreId);
        if (ventes == null)
            return NotFound();
        return Ok(ventes);
    }


    [HttpPost]
    public async Task<ActionResult<VenteDTO>> Post([FromBody] CreateVenteDTO venteDto)
    {
        var vente = await _service.AddVenteAsync(venteDto);

        return Created($"/api/Vente/{vente.Id}", vente);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
    [FromRoute] int id,
    [FromBody] UpdateVenteDTO venteDto)
    {
        if (id != venteDto.Id)
            return BadRequest();
        await _service.UpdateVenteAsync(venteDto);
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteVenteAsync(id);
        return NoContent();
    }
}
