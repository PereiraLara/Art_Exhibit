using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Infrastructure.Data;
using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.Infrastructure.Repositories;

public class EvaluationRepository : IEvaluationRepository
{
    private readonly ApplicationDbContext _context;

    public EvaluationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Evaluation>> GetAllAsync()
    {
        return await _context.Evaluations.AsNoTracking().ToListAsync();
    }

    public async Task<Evaluation?> GetByIdAsync(int id)
    {
        return await _context.Evaluations
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Evaluation>> GetByUserIdAsync(int userId)
    {
        return await _context.Evaluations
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Evaluation>> GetByOeuvreIdAsync(int oeuvreId)
    {
        return await _context.Evaluations
            .AsNoTracking()
            .Where(e => e.OeuvreId == oeuvreId)
            .ToListAsync();
    }

    public async Task<Evaluation?> AddAsync(Evaluation evaluation)
    {
        var entry = await _context.Evaluations.AddAsync(evaluation);
        await _context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(Evaluation evaluation)
    {
        _context.Evaluations.Update(evaluation);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Evaluations.FindAsync(id);
        if (entity != null)
        {
            _context.Evaluations.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int userId, int oeuvreId)
    {
        return await _context.Evaluations
            .AsNoTracking()
            .AnyAsync(e => e.UserId == userId && e.OeuvreId == oeuvreId);
    }
}
