using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.DTOs.Vente;

public class CreateVenteDTO
{
    public int UserId { get; set; }
    public int OeuvreId { get; set; }
    public int Quantity { get; set; }
    public StatusVente Status { get; set; }
    public decimal? Prix { get; set; }

}
