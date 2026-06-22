using PAC.Back_end.Application.DTOs.Evaluation;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Application.Interfaces.Services;
using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.Application.Services;

public class EvaluationService : IEvaluationService
{
    private readonly IEvaluationRepository _repository;

    public EvaluationService(IEvaluationRepository repository)
    {
        _repository = repository;
    }

    private static EvaluationDTO MapToDTO(Evaluation Evaluation)
    {
        return new EvaluationDTO
        {
            Id = Evaluation.Id,
            Score = Evaluation.Score,
            UserId = Evaluation.UserId,
            OeuvreId = Evaluation.OeuvreId,
            //Date = Evaluation.Date,
            Comment = Evaluation.Comment
        };
    }

    public async Task<IEnumerable<EvaluationDTO>> GetAllEvaluationsAsync()
    {
        var Evaluations = await _repository.GetAllAsync();
        return Evaluations.Select(MapToDTO);
    }

    public async Task<EvaluationDTO?> GetEvaluationByIdAsync(int id)
    {
        var Evaluation = await _repository.GetByIdAsync(id);
        return Evaluation == null ? null : MapToDTO(Evaluation);
    }

    public async Task<IEnumerable<EvaluationDTO>> GetEvaluationByUserIdAsync(int userId)
    {
        var evaluations = await _repository.GetByUserIdAsync(userId);
        return evaluations.Select(MapToDTO);
    }

    public async Task<IEnumerable<EvaluationDTO>> GetEvaluationByOeuvreIdAsync(int oeuvreId)
    {
        var evaluations = await _repository.GetByOeuvreIdAsync(oeuvreId);
        return evaluations.Select(MapToDTO);
    }


    public async Task<EvaluationDTO> AddEvaluationAsync(CreateEvaluationDTO dto)
    {
        var exists = await _repository.ExistsAsync(dto.UserId, dto.OeuvreId);

        if (exists)
            throw new InvalidOperationException("User already evaluated this oeuvre.");

        var evaluation = new Evaluation(
            dto.Score,
            dto.UserId,
            dto.OeuvreId,
            dto.Comment
        );

        var created = await _repository.AddAsync(evaluation);

        return MapToDTO(created);
    }


    public async Task UpdateEvaluationAsync(UpdateEvaluationDTO dto)
    {
        var Evaluation = await _repository.GetByIdAsync(dto.Id);

        if (Evaluation == null)
            throw new Exception("Evaluation not found.");

        // Use domain methods only
        //Evaluation.UpdateDate(dto.Date);
        Evaluation.ChangeComment(dto.Comment);
        Evaluation.ChangeScore(dto.Score);

        await _repository.UpdateAsync(Evaluation);
    }

    public async Task DeleteEvaluationAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
