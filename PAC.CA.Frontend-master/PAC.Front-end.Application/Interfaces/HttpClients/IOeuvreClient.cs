using PAC.Front_end.Application.DTOs.Oeuvre;
using System;
using System.Collections.Generic;
using System.Text;

namespace PAC.Front_end.Application.Interfaces.HttpClients;

public interface IOeuvreClient
{
    Task<OeuvreDTO[]> GetOeuvresAsync();
    Task<OeuvreDTO?> GetOeuvreByIdAsync(int id);
    Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreDTO oeuvreDto);
    //Task<OeuvreDTO> AddOeuvreAsync(CreateOeuvreRequest oeuvreDto);
    Task UpdateOeuvreAsync(UpdateOeuvreDTO oeuvreDto);
    Task DeleteOeuvreAsync(int id);
}
