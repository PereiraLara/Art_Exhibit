using PAC.Front_end.Application.DTOs.Vente;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.DTOs.Enchere;

public class EnchereDTO : VenteDTO
{
    public decimal MiseMin { get; set; }
    public DateTime DateDebut { get; set; }
    public TimeSpan Duree { get; set; }
    public decimal? PrixReserve { get; set; }
}
