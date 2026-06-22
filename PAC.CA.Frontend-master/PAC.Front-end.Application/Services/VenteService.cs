using PAC.Front_end.Application.DTOs.Vente;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Services;

public class VenteService : IVenteService
{
    private readonly IVenteClient _venteClient;
    private readonly IOeuvreClient _oeuvreClient;


    public VenteService(IVenteClient venteClient,
        IOeuvreClient oeuvreClient)
    {
        _venteClient = venteClient;
        _oeuvreClient = oeuvreClient;
    }
 
    public async Task<IEnumerable<VenteDTO>> GetAllVentesAsync()
    {
        return await _venteClient.GetAllVentesAsync();
    }

    public async Task<VenteDTO?> GetVenteByIdAsync(int id)
    {
        return await _venteClient.GetVenteByIdAsync(id);
    }

    public async Task<IEnumerable<VenteDTO>> GetVenteByUserIdAsync(int userId)
    {
        return await _venteClient.GetVenteByUserIdAsync(userId);
    }

    public async Task<IEnumerable<VenteDTO>> GetVenteByOeuvreIdAsync(int oeuvreId)
    {
        return await _venteClient.GetVenteByOeuvreIdAsync(oeuvreId);
    }

    public async Task<VenteDTO> AddVenteAsync(CreateVenteDTO venteDto)
    {
        return await _venteClient.AddVenteAsync(venteDto);
    }

    public async Task UpdateVenteAsync(UpdateVenteDTO venteDto)
    {
        await _venteClient.UpdateVenteAsync(venteDto);
    }

    public async Task DeleteVenteAsync(int id)
    {
        await _venteClient.DeleteVenteAsync(id);
    }
}
