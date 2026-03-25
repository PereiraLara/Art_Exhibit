using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Domain.Entities;
using PAC.Back_end.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Infrastructure.Repositories;

public class VenteRepository : IVenteRepository
{
    private readonly ApplicationDbContext _context;

    public VenteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vente>> GetAllAsync()
    {
        return await _context.Ventes.AsNoTracking().ToListAsync();
    }

    public async Task<Vente?> GetByIdAsync(int id)
    {
        return await _context.Ventes
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Vente>> GetByUserIdAsync(int userId)
    {
        return await _context.Ventes
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Vente>> GetByOeuvreIdAsync(int oeuvreId)
    {
        return await _context.Ventes
            .AsNoTracking()
            .Where(e => e.OeuvreId == oeuvreId)
            .ToListAsync();
    }

    public async Task<Vente?> AddAsync(Vente vente)
    {
        var entry = await _context.Ventes.AddAsync(vente);
        await _context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(Vente vente)
    {
        _context.Ventes.Update(vente);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Ventes.FindAsync(id);
        if (entity != null)
        {
            _context.Ventes.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int userId, int oeuvreId)
    {
        return await _context.Ventes
            .AsNoTracking()
            .AnyAsync(e => e.UserId == userId && e.OeuvreId == oeuvreId);
    }
}