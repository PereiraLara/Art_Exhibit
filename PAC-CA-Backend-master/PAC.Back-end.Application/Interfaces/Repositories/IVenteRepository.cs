using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Interfaces.Repositories;

public interface IVenteRepository
{
    Task<IEnumerable<Vente>> GetAllAsync();
    Task<Vente?> GetByIdAsync(int id);
    Task<IEnumerable<Vente>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Vente>> GetByOeuvreIdAsync(int oeuvreId);
    Task<Vente?> AddAsync(Vente vente);
    Task UpdateAsync(Vente vente);
    Task DeleteAsync(int id);
}

