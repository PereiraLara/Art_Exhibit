using PAC.Front_end.Application.DTOs.User;
using PAC.Front_end.Application.DTOs.User.Login;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Services;

public class UserService : IUserService
{
    private readonly IUserClient _userClient;

    public UserService(IUserClient userClient)
    {
        _userClient = userClient;
    }

    public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
    {
        return await _userClient.GetUsersAsync();
    }

    public async Task<UserDTO?> GetUserByIdAsync(int id)
    {
        return await _userClient.GetUserByIdAsync(id);
    }

    public async Task<UserDTO> AddUserAsync(CreateUserDTO userDto)
    {
        return await _userClient.AddUserAsync(userDto);
    }

    public async Task UpdateUserAsync(UpdateUserDTO userDto)
    {
        await _userClient.UpdateUserAsync(userDto);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _userClient.DeleteUserAsync(id);
    }

    public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO userDto)
    {
        return await _userClient.LoginAsync(userDto);
    } 
}
