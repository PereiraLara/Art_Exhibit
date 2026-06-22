using PAC.Back_end.Application.DTOs.Oeuvre;
using PAC.Back_end.Application.DTOs.Vente;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Services;

public class VenteService : IVenteService
{
    private readonly IVenteRepository _repository;
    private readonly IOeuvreRepository _oeuvreRepository;

    public VenteService(
        IVenteRepository repository,
        IOeuvreRepository oeuvreRepository)
    {
        _repository = repository;
        _oeuvreRepository = oeuvreRepository;
    }

    private static VenteDTO MapToDTO(Vente vente)
    {
        return new VenteDTO
        {
            Id = vente.Id,
            Status = vente.Status,
            UserId = vente.UserId,
            OeuvreId = vente.OeuvreId,
            Quantity = vente.Quantity,
            Prix = vente.Prix,
            Date = vente.Date
        };
    }

    public async Task<IEnumerable<VenteDTO>> GetAllVentesAsync()
    {
        var Ventes = await _repository.GetAllAsync();
        return Ventes.Select(MapToDTO);
    }

    public async Task<VenteDTO?> GetVenteByIdAsync(int id)
    {
        var Vente = await _repository.GetByIdAsync(id);
        return Vente == null ? null : MapToDTO(Vente);
    }

    public async Task<IEnumerable<VenteDTO>> GetVenteByUserIdAsync(int userId)
    {
        var Ventes = await _repository.GetByUserIdAsync(userId);
        return Ventes.Select(MapToDTO);
    }

    public async Task<IEnumerable<VenteDTO>> GetVenteByOeuvreIdAsync(int oeuvreId)
    {
        var Ventes = await _repository.GetByOeuvreIdAsync(oeuvreId);
        return Ventes.Select(MapToDTO);
    }


    public async Task<VenteDTO> AddVenteAsync(CreateVenteDTO dto)
    {
        if (dto.Quantity <= 0)
            throw new Exception("Quantity must be greater than zero.");

        var oeuvre = await _oeuvreRepository.GetByIdAsync(dto.OeuvreId);

        if (oeuvre == null)
            throw new Exception("Oeuvre not found.");

        if (oeuvre.Stock < dto.Quantity)
            throw new Exception("Stock not available.");

        if (oeuvre.Status != Status.EnVente)
            throw new Exception("Oeuvre not available for sale.");

        if (dto.Status != StatusVente.Annulee)
            oeuvre.DecreaseStock(dto.Quantity);

        if (dto.Status == StatusVente.EnAttentePaiement && oeuvre.Stock == 0)
        {
            oeuvre.ChangeStatus(Status.Vendu);
        }

        var vente = new Vente(
            dto.UserId,
            dto.OeuvreId,
            dto.Quantity,
            dto.Status,
            oeuvre.Prix * dto.Quantity
        );

        oeuvre.ChangeStatus(Status.EnVente);

        var created = await _repository.AddAsync(vente);

        await _oeuvreRepository.UpdateAsync(oeuvre);

        return MapToDTO(created);
    }



    public async Task UpdateVenteAsync(UpdateVenteDTO dto)
    {
        var vente = await _repository.GetByIdAsync(dto.Id);

        if (vente == null)
            throw new Exception("Vente not found.");

        var oeuvre = await _oeuvreRepository.GetByIdAsync(vente.OeuvreId);

        if (oeuvre == null)
            throw new Exception("Oeuvre not found.");

        StatusVente oldStatus = vente.Status;
        vente.ChangeStatus(dto.Status);

        if (dto.Status == StatusVente.Annulee)
        {
            oeuvre.Restock(vente.Quantity);
        }

        if (oldStatus != StatusVente.EnAttentePaiement && dto.Status == StatusVente.EnAttentePaiement && oeuvre.Stock == 0)
        {
            oeuvre.ChangeStatus(Status.Vendu);
        }

        await _repository.UpdateAsync(vente);
        await _oeuvreRepository.UpdateAsync(oeuvre);
    }


    public async Task DeleteVenteAsync(int id)
    {
        var vente = await _repository.GetByIdAsync(id);
        var oeuvre = await _oeuvreRepository.GetByIdAsync(vente.OeuvreId);

        oeuvre.ChangeStatus(Status.Valide);

        await _repository.DeleteAsync(id);
    }
}
