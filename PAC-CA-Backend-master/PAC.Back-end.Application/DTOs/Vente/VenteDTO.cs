using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PAC.Back_end.Application.DTOs.Vente;

public class VenteDTO
{
    public int Id { get; set; }
    public StatusVente Status { get; set; }
    public int UserId { get; set; }
    public decimal? Prix { get; set; }
    public int OeuvreId { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
}

