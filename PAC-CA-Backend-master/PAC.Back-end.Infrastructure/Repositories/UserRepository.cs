using Microsoft.EntityFrameworkCore;
using PAC.Back_end.Application.Interfaces.Repositories;
using PAC.Back_end.Domain.Entities;
using PAC.Back_end.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Back_end.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.AsNoTracking().ToListAsync();
    }
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(prd => prd.Id == id);
    }
    public async Task<User?> AddAsync(User User)
    {
        await _context.Users.AddAsync(User);
        await _context.SaveChangesAsync();
        return User;
    }
    public async Task UpdateAsync(User User)
    {
        _context.Users.Update(User);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id)
    {
        var User = await _context.Users.FindAsync(id);
        if (User != null)
        {
            _context.Users.Remove(User);
            await _context.SaveChangesAsync();
        }
    }
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> ExistsByUsernameAsync(string username)
    {
        return await _context.Users.AnyAsync(u => u.Username == username);
    }
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

}
