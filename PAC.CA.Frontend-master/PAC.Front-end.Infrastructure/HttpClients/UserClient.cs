using PAC.Front_end.Application.DTOs;
using PAC.Front_end.Application.DTOs.User;
using PAC.Front_end.Application.DTOs.User.Login;
using PAC.Front_end.Application.Interfaces.HttpClients;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace PAC.Front_end.Infrastructure.HttpClients;

public class UserClient : IUserClient
{
    private readonly HttpClient _http;

    public UserClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<UserDTO[]> GetUsersAsync()
    {
        return await _http.GetFromJsonAsync<UserDTO[]>("api/user") ?? [];
    }

    public async Task<UserDTO?> GetUserByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<UserDTO>($"api/user/{id}");
    }

    public async Task<UserDTO> AddUserAsync(CreateUserDTO userDto)
    {
        var response = await _http.PostAsJsonAsync("api/user", userDto);

        if (!response.IsSuccessStatusCode)
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();

            throw new Exception(problem?.Title ?? "Request failed");
        }

        return await response.Content.ReadFromJsonAsync<UserDTO>()
               ?? throw new Exception("Invalid server response");
    }

    public async Task UpdateUserAsync(UpdateUserDTO userDto)
    {
        var response = await _http.PutAsJsonAsync($"api/user/{userDto.Id}", userDto);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteUserAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/user/{id}");

        response.EnsureSuccessStatusCode();
    }

    public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO userDto)
    {
        var response = await _http.PostAsJsonAsync("api/user/login", userDto);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<LoginResponseDTO>()
               ?? throw new Exception("Login failed");
    }
}
