using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.DTOs.Enchere;

public class UpdateEnchereDTO
{
    public int Id { get; set; }
    public decimal MiseMin { get; set; }
    public int UserId { get; set; }
    public StatusVente Status { get; set; }
}
