using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PAC.Front_end.Application.DTOs.Oeuvre;

public class UpdateOeuvreDTO
{
    public int Id { get; set; }
    public byte[]? Image { get; set; } = null;
    public string Nom { get; set; } = default!;
    public Status Status { get; set; } = default!;
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public OeuvreType Type { get; set; }
    public Style? Style { get; set; }
    public string? Description { get; set; }
}
