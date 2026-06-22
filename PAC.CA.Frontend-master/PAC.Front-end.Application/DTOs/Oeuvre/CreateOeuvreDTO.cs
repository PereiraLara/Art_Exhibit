using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.DTOs.Oeuvre;

public class CreateOeuvreDTO
{
    public int ArtistId { get; set; }
    public byte[]? Image { get; set; } = null;
    public string Nom { get; set; } = default!;
    public Status Status { get; set; } = default!;
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public OeuvreType Type { get; set; }
    public Style? Style { get; set; }
    public string? Description { get; set; }
}