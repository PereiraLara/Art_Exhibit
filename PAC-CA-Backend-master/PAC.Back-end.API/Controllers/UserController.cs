using Microsoft.AspNetCore.Mvc;
using PAC.Back_end.Application.DTOs;
using PAC.Back_end.Application.DTOs.User;
using PAC.Back_end.Application.DTOs.User.Login;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Application.Services;

namespace PAC.Back_end.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _service;
    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        return Ok(await _service.GetAllUsersAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDTO>> GetAsync(int id)
    {
        var User = await _service.GetUserByIdAsync(id);
        if (User == null)
            return NotFound();
        return Ok(User);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateUserDTO UserDto)
    {
        try
        {
            var user = await _service.AddUserAsync(UserDto);
            return Ok(user);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(UpdateUserDTO UserDto)
    {
        await _service.UpdateUserAsync(UserDto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteUserAsync(id);
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDTO dto)
    {
        var result = await _service.LoginAsync(dto);
        return Ok(result);
    }

}
