using System;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.JavaScript;

namespace PAC.Front_end.Application.DTOs.Oeuvre;

public class OeuvreDTO
{
    public int Id { get; set; }
    public int ArtistId { get; set; }
    public byte[]? Image { get; set; } = null;
    public string Nom { get; set; } = string.Empty;
    public Status Status { get; set; }
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public OeuvreType Type { get; set; }
    public Style? Style { get; set; }
    public string? Description { get; set; }
}
