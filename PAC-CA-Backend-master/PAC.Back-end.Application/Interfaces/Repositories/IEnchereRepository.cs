using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Interfaces.Repositories;

public interface IEnchereRepository
{
    Task<IEnumerable<Enchere>> GetAllAsync();
    Task<Enchere?> GetByIdAsync(int id);
    Task<IEnumerable<Enchere>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Enchere>> GetByOeuvreIdAsync(int oeuvreId);
    Task<Enchere?> AddAsync(Enchere enchere);
    Task UpdateAsync(Enchere enchere);
    Task DeleteAsync(int id);
}


