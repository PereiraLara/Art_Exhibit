using PAC.Front_end.Application.DTOs.Oeuvre;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Services;

public class OeuvreService : IOeuvreService
{

    private readonly IOeuvreClient _oeuvreClient;

    public OeuvreService(IOeuvreClient oeuvreClient)
    {
        _oeuvreClient = oeuvreClient;
    }

    public async Task<OeuvreDTO[]> GetAllOeuvresAsync()
    {
        return await _oeuvreClient.GetOeuvresAsync();
    }

    public async Task<OeuvreDTO?> GetOeuvreByIdAsync(int id)
    {
        return await _oeuvreClient.GetOeuvreByIdAsync(id);
    }

    //public async Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreRequest oeuvreDto)
    //{
    //    return await _oeuvreClient.AddOeuvreAsync(oeuvreDto);
    //}

    public async Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreDTO oeuvreDto)
    {
        return await _oeuvreClient.AddOeuvreAsync(oeuvreDto);
    }

    public async Task UpdateOeuvreAsync(UpdateOeuvreDTO oeuvreDto)
    {
        await _oeuvreClient.UpdateOeuvreAsync(oeuvreDto);
    }

    public async Task DeleteOeuvreAsync(int id)
    {
        await _oeuvreClient.DeleteOeuvreAsync(id);
    }
}