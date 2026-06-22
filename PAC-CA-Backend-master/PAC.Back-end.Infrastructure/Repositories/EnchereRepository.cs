using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Domain.Entities;
using PAC.Back_end.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Infrastructure.Repositories;

public class EnchereRepository : IEnchereRepository
{
    private readonly ApplicationDbContext _context;

    public EnchereRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Enchere>> GetAllAsync()
    {
        return await _context.Encheres.AsNoTracking().ToListAsync();
    }

    public async Task<Enchere?> GetByIdAsync(int id)
    {
        return await _context.Encheres
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Enchere>> GetByUserIdAsync(int userId)
    {
        return await _context.Encheres
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Enchere>> GetByOeuvreIdAsync(int oeuvreId)
    {
        return await _context.Encheres
            .AsNoTracking()
            .Where(e => e.OeuvreId == oeuvreId)
            .ToListAsync();
    }

    public async Task<Enchere?> AddAsync(Enchere Enchere)
    {
        var entry = await _context.Encheres.AddAsync(Enchere);
        await _context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(Enchere Enchere)
    {
        _context.Encheres.Update(Enchere);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Encheres.FindAsync(id);
        if (entity != null)
        {
            _context.Encheres.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int userId, int oeuvreId)
    {
        return await _context.Encheres
            .AsNoTracking()
            .AnyAsync(e => e.UserId == userId && e.OeuvreId == oeuvreId);
    }
}