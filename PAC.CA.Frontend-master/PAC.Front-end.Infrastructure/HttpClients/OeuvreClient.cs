using Microsoft.AspNetCore.Mvc;
using PAC.Front_end.Application.DTOs;
using PAC.Front_end.Application.DTOs.Oeuvre;
using PAC.Front_end.Application.DTOs.User;
using PAC.Front_end.Application.Interfaces.HttpClients;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace PAC.Front_end.Infrastructure.HttpClients;

public class OeuvreClient : IOeuvreClient
{
    private readonly HttpClient _http;

    public OeuvreClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<OeuvreDTO[]> GetOeuvresAsync()
    {
        return await _http.GetFromJsonAsync<OeuvreDTO[]>("api/oeuvre") ?? [];
    }

    public async Task<OeuvreDTO?> GetOeuvreByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<OeuvreDTO>($"api/oeuvre/{id}");
    }

    public async Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreDTO oeuvreDto)
    {
        var response = await _http.PostAsJsonAsync("api/oeuvre", oeuvreDto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OeuvreDTO>()
               ?? throw new Exception("Invalid server response");
    }


    public async Task UpdateOeuvreAsync(UpdateOeuvreDTO oeuvreDto)
    {
        var response = await _http.PutAsJsonAsync($"api/oeuvre/{oeuvreDto.Id}", oeuvreDto);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteOeuvreAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/oeuvre/{id}");

        response.EnsureSuccessStatusCode();
    }
}
