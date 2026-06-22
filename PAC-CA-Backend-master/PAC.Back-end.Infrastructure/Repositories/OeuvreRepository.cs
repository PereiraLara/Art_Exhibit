using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Domain.Entities;
using PAC.Back_end.Infrastructure.Data;

namespace PAC.Back_end.Infrastructure.Repositories;

public class OeuvreRepository : IOeuvreRepository
{
    private readonly ApplicationDbContext _context;
    public OeuvreRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Oeuvre>> GetAllAsync()
    {
        return await _context.Oeuvres.AsNoTracking().ToListAsync();
    }
    public async Task<Oeuvre?> GetByIdAsync(int id)
    {
        return await _context.Oeuvres.AsNoTracking().FirstOrDefaultAsync(prd => prd.Id == id);
    }
    public async Task<IEnumerable<Oeuvre>> GetByArtistIdAsync(int artistId)
    {
        return await _context.Oeuvres
            .AsNoTracking()
            .Where(e => e.ArtistId == artistId)
            .ToListAsync();
    }
    public async Task<Oeuvre?> AddAsync(Oeuvre Oeuvre)
    {
        await _context.Oeuvres.AddAsync(Oeuvre);
        await _context.SaveChangesAsync();
        return Oeuvre;
    }
    public async Task UpdateAsync(Oeuvre Oeuvre)
    {
        _context.Oeuvres.Update(Oeuvre);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var Oeuvre = await _context.Oeuvres.FindAsync(id);
        if (Oeuvre != null)
        {
            _context.Oeuvres.Remove(Oeuvre);
            await _context.SaveChangesAsync();
        }
    }
}
