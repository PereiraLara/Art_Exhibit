using PAC.Back_end.Application.DTOs.Enchere;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Services;

public class EnchereService : IEnchereService
{
    private readonly IEnchereRepository _repository;
    private readonly IOeuvreRepository _oeuvreRepository;

    public EnchereService(
        IEnchereRepository repository,
        IOeuvreRepository oeuvreRepository)
    {
        _repository = repository;
        _oeuvreRepository = oeuvreRepository;
    }

    private static EnchereDTO MapToDTO(Enchere Enchere)
    {
        return new EnchereDTO
        {
            Id = Enchere.Id,
            Status = Enchere.Status,
            UserId = Enchere.UserId,
            OeuvreId = Enchere.OeuvreId,
            Quantity = Enchere.Quantity,
            Date = Enchere.Date,
            MiseMin = Enchere.MiseMin,
            DateDebut = Enchere.DateDebut,
            Duree = Enchere.Duree
        };
    }

    public async Task<IEnumerable<EnchereDTO>> GetAllEncheresAsync()
    {
        var Encheres = await _repository.GetAllAsync();
        return Encheres.Select(MapToDTO);
    }

    public async Task<EnchereDTO?> GetEnchereByIdAsync(int id)
    {
        var Enchere = await _repository.GetByIdAsync(id);
        return Enchere == null ? null : MapToDTO(Enchere);
    }

    public async Task<IEnumerable<EnchereDTO>> GetEnchereByUserIdAsync(int userId)
    {
        var Encheres = await _repository.GetByUserIdAsync(userId);
        return Encheres.Select(MapToDTO);
    }

    public async Task<IEnumerable<EnchereDTO>> GetEnchereByOeuvreIdAsync(int oeuvreId)
    {
        var Encheres = await _repository.GetByOeuvreIdAsync(oeuvreId);
        return Encheres.Select(MapToDTO);
    }


    public async Task<EnchereDTO> AddEnchereAsync(CreateEnchereDTO dto)
    {
        var oeuvre = await _oeuvreRepository.GetByIdAsync(dto.OeuvreId);

        if (oeuvre == null)
            throw new Exception("Oeuvre not found.");
        
        if(oeuvre.Status != Status.Valide)
            throw new Exception("Oeuvre not available for sale.");


        var Enchere = new Enchere(
            dto.OeuvreId,
            dto.Duree,
            dto.MiseMin,
            dto.Prix
        );

        oeuvre.ChangeStatus(Status.EnEnchere);

        var created = await _repository.AddAsync(Enchere);

        await _oeuvreRepository.UpdateAsync(oeuvre);

        return MapToDTO(created);
    }



    public async Task UpdateEnchereAsync(UpdateEnchereDTO dto)
    {
        var Enchere = await _repository.GetByIdAsync(dto.Id);

        if (Enchere == null)
            throw new Exception("Enchere not found.");

        var oeuvre = await _oeuvreRepository.GetByIdAsync(Enchere.OeuvreId);

        if (oeuvre == null)
            throw new Exception("Oeuvre not found.");

        //if(TimeOnly.FromDateTime(Enchere.DateDebut.Add(Enchere.Duree)) < TimeOnly.FromDateTime(DateTime.Now))
        //    throw new Exception("Enchere already ended.");
        var endTime = Enchere.DateDebut.Add(Enchere.Duree);

        if (DateTime.UtcNow >= endTime)
        {
            throw new Exception("Enchere already ended.");
        }

        if (endTime - DateTime.UtcNow <= TimeSpan.FromMinutes(3))
        {
            Enchere.Duree = Enchere.Duree.Add(TimeSpan.FromMinutes(5));
        }
        //if (TimeOnly.FromDateTime(Enchere.DateDebut.Add(Enchere.Duree)) == TimeOnly.FromDateTime(DateTime.Now.AddMinutes(3)))
        //    Enchere.Duree = Enchere.Duree.Add(TimeSpan.FromMinutes(5));

        if ((DateTime.UtcNow >= Enchere.DateDebut + Enchere.Duree) && Enchere.MiseMin == 0)
        {
            oeuvre.ChangeStatus(Status.Valide);
            Enchere.ChangeStatus(StatusVente.Annulee);
        }

        Enchere.ChangeMiseMin(dto.MiseMin, dto.UserId);


        await _repository.UpdateAsync(Enchere);
        await _oeuvreRepository.UpdateAsync(oeuvre);
    }

    //public async Task CheckAndCloseEncheresAsync()
    //{
    //    var encheres = await _repository.GetAllAsync();

    //    foreach (var enchere in encheres)
    //    {
    //        if (!enchere.IsFinished())
    //            continue;

    //        var oeuvre = await _oeuvreRepository.GetByIdAsync(enchere.OeuvreId);

    //        if (enchere.MiseMin > 0)
    //        {
    //            oeuvre.ChangeStatus(Status.Vendu);
    //            enchere.ChangeStatus(StatusVente.Payee);
    //        }
    //        else
    //        {
    //            oeuvre.ChangeStatus(Status.Valide);
    //            enchere.ChangeStatus(StatusVente.Annulee);
    //        }

    //        await _repository.UpdateAsync(enchere);
    //        await _oeuvreRepository.UpdateAsync(oeuvre);
    //    }
    //}


    public async Task DeleteEnchereAsync(int id)
    {
        var Enchere = await _repository.GetByIdAsync(id);
        var oeuvre = await _oeuvreRepository.GetByIdAsync(Enchere.OeuvreId);

        oeuvre.ChangeStatus(Status.Valide);

        await _repository.DeleteAsync(id);
    }
}

