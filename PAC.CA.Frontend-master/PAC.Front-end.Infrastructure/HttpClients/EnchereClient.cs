using Microsoft.AspNetCore.Mvc;
using PAC.Front_end.Application.DTOs.Enchere;
using PAC.Front_end.Application.Interfaces.HttpClients;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace PAC.Front_end.Infrastructure.HttpClients;

public class EnchereClient : IEnchereClient
{
    private readonly HttpClient _http;

    public EnchereClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<EnchereDTO[]> GetAllEncheresAsync()
    {
        return await _http.GetFromJsonAsync<EnchereDTO[]>("api/enchere") ?? [];
    }

    public async Task<EnchereDTO?> GetEnchereByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<EnchereDTO>($"api/enchere/{id}");
    }

    public async Task<IEnumerable<EnchereDTO>> GetEnchereByUserIdAsync(int userId)
    {
        return await _http.GetFromJsonAsync<EnchereDTO[]>($"api/enchere/user/{userId}") ?? [];
    }

    public async Task<IEnumerable<EnchereDTO>> GetEnchereByOeuvreIdAsync(int oeuvreId)
    {
        return await _http.GetFromJsonAsync<EnchereDTO[]>($"api/enchere/oeuvre/{oeuvreId}") ?? [];
    }

    public async Task<EnchereDTO> AddEnchereAsync(CreateEnchereDTO enchereDto)
    {
        var response = await _http.PostAsJsonAsync("api/enchere", enchereDto);

        if (!response.IsSuccessStatusCode)
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            throw new Exception(problem?.Title ?? "Request failed");
        }

        return await response.Content.ReadFromJsonAsync<EnchereDTO>()
               ?? throw new Exception("Invalid server response");
    }

    public async Task UpdateEnchereAsync(UpdateEnchereDTO enchereDto)
    {
        var response = await _http.PutAsJsonAsync($"api/enchere/{enchereDto.Id}", enchereDto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteEnchereAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/enchere/{id}");
        response.EnsureSuccessStatusCode();
    }
}
