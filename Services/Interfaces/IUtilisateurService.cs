using EcoReno.Dtos;

namespace EcoReno.Interfaces;

public interface IUtilisateurService
{
    // US6
    Task<List<UtilisateurDto>> GetEmployesAsync();
}