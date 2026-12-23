using EcoReno.Data;
using EcoReno.Interfaces;
using EcoReno.Dtos;
using EcoReno.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoReno.Services;

public class UtilisateurService : IUtilisateurService
{
    private readonly AppDbContext _context;

    public UtilisateurService(AppDbContext context)
    {
        _context = context;
    }

    // US6 : Récupération des employés
    public async Task<List<UtilisateurDto>> GetEmployesAsync()
    {
        return await _context.Utilisateurs
            .AsNoTracking()
            .Where(u => u.Role == Role.EMPLOYE)
            .OrderBy(u => u.Nom)
            .Select(u => new UtilisateurDto
            {
                Id = u.Id,
                Nom = u.Nom
            })
            .ToListAsync();
    }
}
