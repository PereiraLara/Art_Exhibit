using PAC.Front_end.Application.DTOs.Oeuvre;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Interfaces.Services;

public interface IOeuvreService
{
    Task<OeuvreDTO[]> GetAllOeuvresAsync();
    Task<OeuvreDTO?> GetOeuvreByIdAsync(int id);
    //Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreRequest OeuvreDto);
    Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreDTO OeuvreDto);
    Task UpdateOeuvreAsync(UpdateOeuvreDTO OeuvreDto);
    Task DeleteOeuvreAsync(int id);
}
