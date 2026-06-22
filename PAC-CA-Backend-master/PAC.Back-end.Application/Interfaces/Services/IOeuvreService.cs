using PAC.Back_end.Application.DTOs;
using PAC.Back_end.Application.DTOs.Oeuvre;
using PAC.Back_end.Application.DTOs.Vente;

namespace PAC.Back_end.Application.Interfaces.Services;

public interface IOeuvreService
{
    Task<IEnumerable<OeuvreDTO>> GetAllOeuvresAsync();
    Task<OeuvreDTO?> GetOeuvreByIdAsync(int id);
    Task<IEnumerable<OeuvreDTO>> GetOeuvreByArtistIdAsync(int artistId);
    Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreDTO oeuvreDto);
    Task UpdateOeuvreAsync(UpdateOeuvreDTO oeuvreDto);
    Task DeleteOeuvreAsync(int id);
}
