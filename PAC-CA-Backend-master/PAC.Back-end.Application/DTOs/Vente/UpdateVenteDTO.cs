using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.DTOs.Vente;

public class UpdateVenteDTO
{
    public int Id { get; set; }
    public StatusVente Status { get; set; }
    public decimal? Prix { get; set; }
}
