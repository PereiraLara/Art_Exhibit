using PAC.Back_end.Application.DTOs.Oeuvre;
using PAC.Back_end.Application.DTOs.Vente;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.Application.Services;

public class OeuvreService : IOeuvreService
{
    private readonly IOeuvreRepository _repository;

    public OeuvreService(IOeuvreRepository repository)
    {
        _repository = repository;
    }

    private static OeuvreDTO MapToDTO(Oeuvre oeuvre)
    {
        return new OeuvreDTO
        {
            Id = oeuvre.Id,
            ArtistId = oeuvre.ArtistId,
            Image = oeuvre.Image,
            Nom = oeuvre.Nom,
            Description = oeuvre.Description,
            Prix = oeuvre.Prix,
            Stock = oeuvre.Stock,
            Status = oeuvre.Status,
            Type = oeuvre.Type,
            Style = oeuvre.Style
        };
    }

    public async Task<IEnumerable<OeuvreDTO>> GetAllOeuvresAsync()
    {
        var oeuvres = await _repository.GetAllAsync();
        return oeuvres.Select(MapToDTO);
    }

    public async Task<OeuvreDTO?> GetOeuvreByIdAsync(int id)
    {
        var oeuvre = await _repository.GetByIdAsync(id);
        return oeuvre == null ? null : MapToDTO(oeuvre);
    }

    public async Task<IEnumerable<OeuvreDTO>> GetOeuvreByArtistIdAsync(int artistId)
    {
        var Oeuvres = await _repository.GetByArtistIdAsync(artistId);
        return Oeuvres.Select(MapToDTO);
    }

    public async Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreDTO dto)
    {
        var oeuvre = new Oeuvre(
            dto.ArtistId,
            dto.Image,
            dto.Nom,
            dto.Status,
            dto.Prix,
            dto.Stock,
            dto.Type,
            dto.Style,
            dto.Description
        );

        var created = await _repository.AddAsync(oeuvre);

        return MapToDTO(created);
    }

    public async Task UpdateOeuvreAsync(UpdateOeuvreDTO dto)
    {
        var oeuvre = await _repository.GetByIdAsync(dto.Id);

        if (oeuvre == null)
            throw new Exception("Oeuvre not found.");

        oeuvre.UpdatePrice(dto.Prix);
        oeuvre.ChangeDescription(dto.Description);
        oeuvre.ChangeStatus(dto.Status);

        // If stock changed
        if (dto.Stock > oeuvre.Stock)
            oeuvre.Restock(dto.Stock - oeuvre.Stock);
        else if (dto.Stock < oeuvre.Stock)
            oeuvre.DecreaseStock(oeuvre.Stock - dto.Stock);

        await _repository.UpdateAsync(oeuvre);
    }

    public async Task DeleteOeuvreAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
