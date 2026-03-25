using Microsoft.AspNetCore.Mvc;
using PAC.Back_end.Application.DTOs;
using PAC.Back_end.Application.DTOs.Evaluation;
using PAC.Back_end.Application.Interfaces.Services;

namespace PAC.Back_end.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EvaluationController : ControllerBase
{
    private readonly IEvaluationService _service;
    public EvaluationController(IEvaluationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        return Ok(await _service.GetAllEvaluationsAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EvaluationDTO>> GetAsync(int id)
    {
        var Evaluation = await _service.GetEvaluationByIdAsync(id);
        if (Evaluation == null)
            return NotFound();
        return Ok(Evaluation);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateEvaluationDTO EvaluationDto)
    {
        var Evaluation = await _service.AddEvaluationAsync(EvaluationDto);
        return Ok(Evaluation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(UpdateEvaluationDTO EvaluationDto)
    {
        await _service.UpdateEvaluationAsync(EvaluationDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteEvaluationAsync(id);
        return NoContent();
    }
}
