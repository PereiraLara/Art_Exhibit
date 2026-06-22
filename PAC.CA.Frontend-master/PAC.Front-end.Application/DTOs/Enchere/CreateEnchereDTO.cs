using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.DTOs.Enchere;

public class CreateEnchereDTO
{
    public int OeuvreId { get; set; }
    public decimal MiseMin { get; set; }
    public TimeSpan Duree { get; set; }
    public decimal? PrixReserve { get; set; }
    public StatusVente Status { get; set; }
}
