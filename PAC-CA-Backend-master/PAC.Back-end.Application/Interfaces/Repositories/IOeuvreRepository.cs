using PAC.Back_end.Domain.Entities;

namespace PAC.Back_end.Application.Interfaces.Repositories;

public interface IOeuvreRepository
{
    Task<IEnumerable<Oeuvre>> GetAllAsync();
    Task<Oeuvre?> GetByIdAsync(int id);
    Task<IEnumerable<Oeuvre>> GetByArtistIdAsync(int artistId);
    Task<Oeuvre?> AddAsync(Oeuvre oeuvre);
    Task UpdateAsync(Oeuvre oeuvre);
    Task DeleteAsync(int id);
}
