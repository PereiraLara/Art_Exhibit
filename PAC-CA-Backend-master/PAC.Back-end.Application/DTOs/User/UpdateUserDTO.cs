using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.Application.DTOs.User;

public class UpdateUserDTO
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    public Niveau Niveau { get; set; } = default!;
    public string Password { get; set; } = null!;
    public string Username { get; set; } = null!;
}
