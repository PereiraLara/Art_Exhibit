using Microsoft.AspNetCore.Mvc;
using PAC.Front_end.Application.DTOs.Vente;
using PAC.Front_end.Application.Interfaces.HttpClients;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace PAC.Front_end.Infrastructure.HttpClients;

public class VenteClient : IVenteClient
{
    private readonly HttpClient _http;

    public VenteClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<VenteDTO[]> GetAllVentesAsync()
    {
        return await _http.GetFromJsonAsync<VenteDTO[]>("api/vente") ?? [];
    }

    public async Task<VenteDTO?> GetVenteByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<VenteDTO>($"api/vente/{id}");
    }

    public async Task<IEnumerable<VenteDTO>> GetVenteByUserIdAsync(int userId)
    {
        return await _http.GetFromJsonAsync<VenteDTO[]>($"api/vente/user/{userId}") ?? [];
    }

    public async Task<IEnumerable<VenteDTO>> GetVenteByOeuvreIdAsync(int oeuvreId)
    {
        return await _http.GetFromJsonAsync<VenteDTO[]>($"api/vente/oeuvre/{oeuvreId}") ?? [];
    }

    public async Task<VenteDTO> AddVenteAsync(CreateVenteDTO venteDto)
    {
        var response = await _http.PostAsJsonAsync("api/vente", venteDto);

        if (!response.IsSuccessStatusCode)
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            throw new Exception(problem?.Title ?? "Request failed");
        }

        return await response.Content.ReadFromJsonAsync<VenteDTO>()
               ?? throw new Exception("Invalid server response");
    }

    public async Task UpdateVenteAsync(UpdateVenteDTO venteDto)
    {
        var response = await _http.PutAsJsonAsync($"api/vente/{venteDto.Id}", venteDto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteVenteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/vente/{id}");
        response.EnsureSuccessStatusCode();
    }
}
