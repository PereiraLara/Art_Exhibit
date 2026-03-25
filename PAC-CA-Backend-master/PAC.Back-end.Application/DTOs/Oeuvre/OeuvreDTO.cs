using PAC.Back_end.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace PAC.Back_end.Application.DTOs.Oeuvre;

public class OeuvreDTO
{
    public int Id { get; set; }
    public int ArtistId { get; set; }
    public byte[] Image { get; set; } = null!;
    public string Nom { get; set; } = default!;
    public Status Status { get; set; } = default!;
    public decimal Prix { get; set; }
    public int Stock { get; set; }
    public OeuvreType Type { get; set; }
    public Style? Style { get; set; }
    public string? Description { get; set; }
}
