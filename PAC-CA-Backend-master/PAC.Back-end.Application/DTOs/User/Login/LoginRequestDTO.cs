using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.DTOs.User.Login;

public class LoginRequestDTO
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}

