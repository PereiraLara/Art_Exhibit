using PAC.Back_end.Application.DTOs.Vente;
using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PAC.Back_end.Application.DTOs.Enchere;

public class EnchereDTO : VenteDTO
{
    public decimal MiseMin { get; set; }
    public DateTime DateDebut { get; set; }
    public TimeSpan Duree { get; set; }
}


