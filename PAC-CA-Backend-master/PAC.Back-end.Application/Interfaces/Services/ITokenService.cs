using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}