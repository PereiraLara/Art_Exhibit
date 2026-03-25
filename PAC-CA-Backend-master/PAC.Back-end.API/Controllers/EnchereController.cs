using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PAC.Back_end.Application.DTOs.Enchere;
using PAC.Back_end.Application.Interfaces.Services;

namespace PAC.Back_end.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EnchereController : ControllerBase
{
    private readonly IEnchereService _service;
    public EnchereController(IEnchereService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        return Ok(await _service.GetAllEncheresAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EnchereDTO>> GetByIdAsync(int id)
    {
        var Enchere = await _service.GetEnchereByIdAsync(id);
        if (Enchere == null)
            return NotFound();
        return Ok(Enchere);
    }


    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<EnchereDTO>>> GetByUserIdAsync(int userId)
    {
        var Encheres = await _service.GetEnchereByUserIdAsync(userId);
        if (Encheres == null)
            return NotFound();
        return Ok(Encheres);
    }



    [HttpGet("oeuvre/{oeuvreId}")]
    public async Task<ActionResult<IEnumerable<EnchereDTO>>> GetByOeuvreIdAsync(int oeuvreId)
    {
        var Encheres = await _service.GetEnchereByOeuvreIdAsync(oeuvreId);
        if (Encheres == null)
            return NotFound();
        return Ok(Encheres);
    }


    //[HttpPost]
    //public async Task<IActionResult> Post(CreateEnchereDTO EnchereDto)
    //{
    //    var Enchere = await _service.AddEnchereAsync(EnchereDto);

    //    return CreatedAtAction(nameof(GetByIdAsync), new { id = Enchere.Id }, Enchere);
    //}

    [HttpPost]
    public async Task<ActionResult<EnchereDTO>> Post([FromBody] CreateEnchereDTO EnchereDto)
    {
        var Enchere = await _service.AddEnchereAsync(EnchereDto);

        return Created($"/api/Enchere/{Enchere.Id}", Enchere);
    }


    //[HttpPut("{id}")]
    //public async Task<IActionResult> Put(int id, UpdateEnchereDTO EnchereDto)
    //{
    //    if (id != EnchereDto.Id)
    //        return BadRequest();

    //    await _service.UpdateEnchereAsync(EnchereDto);
    //    return NoContent();
    //}
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
    [FromRoute] int id,
    [FromBody] UpdateEnchereDTO EnchereDto)
    {
        if (id != EnchereDto.Id)
            return BadRequest();
        await _service.UpdateEnchereAsync(EnchereDto);
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteEnchereAsync(id);
        return NoContent();
    }
}
