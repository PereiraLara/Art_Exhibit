using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.DTOs.User.Login;

public class LoginResponseDTO
{
    public int Id { get; set; }
    public string Username { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Token { get; set; } = default!;
}

