using PAC.Front_end.Application.DTOs.Vente;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Interfaces.Services;

public interface IVenteService
{
    Task<IEnumerable<VenteDTO>> GetAllVentesAsync();
    Task<VenteDTO?> GetVenteByIdAsync(int id);
    Task<IEnumerable<VenteDTO>> GetVenteByUserIdAsync(int id);
    Task<IEnumerable<VenteDTO>> GetVenteByOeuvreIdAsync(int id);
    Task<VenteDTO> AddVenteAsync(CreateVenteDTO VenteDto);
    Task UpdateVenteAsync(UpdateVenteDTO VenteDto);
    Task DeleteVenteAsync(int id);
}
