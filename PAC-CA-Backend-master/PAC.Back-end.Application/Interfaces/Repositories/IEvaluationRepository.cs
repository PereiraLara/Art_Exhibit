using PAC.Back_end.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Interfaces.Repositories;

public interface IEvaluationRepository
{
    Task<IEnumerable<Evaluation>> GetAllAsync();
    Task<Evaluation?> GetByIdAsync(int id);
    Task<IEnumerable<Evaluation>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Evaluation>> GetByOeuvreIdAsync(int oeuvreId);
    Task<Evaluation?> AddAsync(Evaluation Evaluation);
    Task UpdateAsync(Evaluation Evaluation);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int userId, int oeuvreId);

}
