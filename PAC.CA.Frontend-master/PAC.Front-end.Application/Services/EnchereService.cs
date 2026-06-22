using PAC.Front_end.Application.DTOs.Enchere;
using PAC.Front_end.Application.Interfaces.HttpClients;
using PAC.Front_end.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Services;

public class EnchereService : IEnchereService
{
    private readonly IEnchereClient _enchereClient;
    private readonly IOeuvreClient _oeuvreClient;


    public EnchereService(IEnchereClient enchereClient,
        IOeuvreClient oeuvreClient)
    {
        _enchereClient = enchereClient;
        _oeuvreClient = oeuvreClient;
    }

    public async Task<IEnumerable<EnchereDTO>> GetAllEncheresAsync()
    {
        return await _enchereClient.GetAllEncheresAsync();
    }

    public async Task<EnchereDTO?> GetEnchereByIdAsync(int id)
    {
        return await _enchereClient.GetEnchereByIdAsync(id);
    }

    public async Task<IEnumerable<EnchereDTO>> GetEnchereByUserIdAsync(int userId)
    {
        return await _enchereClient.GetEnchereByUserIdAsync(userId);
    }

    public async Task<IEnumerable<EnchereDTO>> GetEnchereByOeuvreIdAsync(int oeuvreId)
    {
        return await _enchereClient.GetEnchereByOeuvreIdAsync(oeuvreId);
    }

    public async Task<EnchereDTO> AddEnchereAsync(CreateEnchereDTO enchereDto)
    {
        return await _enchereClient.AddEnchereAsync(enchereDto);
    }

    public async Task UpdateEnchereAsync(UpdateEnchereDTO enchereDto)
    {
        await _enchereClient.UpdateEnchereAsync(enchereDto);
    }

    public async Task DeleteEnchereAsync(int id)
    {
        await _enchereClient.DeleteEnchereAsync(id);
    }
}
