using PAC.Back_end.Application.DTOs.Evaluation;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Application.Interfaces.Services;

public interface IEvaluationService
{
    Task<IEnumerable<EvaluationDTO>> GetAllEvaluationsAsync();
    Task<EvaluationDTO?> GetEvaluationByIdAsync(int id);
    Task<IEnumerable<EvaluationDTO>> GetEvaluationByUserIdAsync(int id);
    Task<IEnumerable<EvaluationDTO>> GetEvaluationByOeuvreIdAsync(int id);
    Task<EvaluationDTO> AddEvaluationAsync(CreateEvaluationDTO EvaluationDto);
    Task UpdateEvaluationAsync(UpdateEvaluationDTO EvaluationDto);
    Task DeleteEvaluationAsync(int id);
}
