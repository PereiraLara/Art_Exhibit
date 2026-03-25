using PAC.Back_end.Application.DTOs.Vente;
using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.DTOs.Enchere;

public class CreateEnchereDTO
{
    public int OeuvreId { get; set; }
    public decimal MiseMin { get; set; }
    public TimeSpan Duree { get; set; }
    public StatusVente Status { get; set; }
    public decimal? Prix { get; set; }

}

