using PAC.Back_end.Application.DTOs.Enchere;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Interfaces.Services;

public interface IEnchereService
{
    Task<IEnumerable<EnchereDTO>> GetAllEncheresAsync();
    Task<EnchereDTO?> GetEnchereByIdAsync(int id);
    Task<IEnumerable<EnchereDTO>> GetEnchereByUserIdAsync(int id);
    Task<IEnumerable<EnchereDTO>> GetEnchereByOeuvreIdAsync(int id);
    Task<EnchereDTO> AddEnchereAsync(CreateEnchereDTO EnchereDto);
    Task UpdateEnchereAsync(UpdateEnchereDTO EnchereDto);
    //Task CheckAndCloseEncheresAsync();
    Task DeleteEnchereAsync(int id);
}
