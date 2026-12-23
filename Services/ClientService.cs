using EcoReno.Data;
using EcoReno.Dtos;
using EcoReno.Interfaces;
using EcoReno.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoReno.Services;

public class ClientService : IClientService
{
    private readonly AppDbContext _context;

    public ClientService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClientDto>> GetAllAsync()
    {
        var clients = await _context.Clients
            .AsNoTracking()
            .ToListAsync();

        return clients.Select(ToDto).ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(long id)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return null;

        return ToDto(client);
    }

    public async Task<ClientDto> CreateAsync(ClientDto dto)
    {
        var client = new Client();
        AppliquerInformations(client, dto);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return ToDto(client);
    }

    public async Task<ClientDto?> UpdateAsync(long id, ClientDto dto)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client == null)
            return null;

        AppliquerInformations(client, dto);
        await _context.SaveChangesAsync();

        return ToDto(client);
    }

    // Copier seulement les propriétés autorisées : ne jamais modifier l'Id.
    private static void AppliquerInformations(Client client, ClientDto dto)
    {
        client.Nom = dto.Nom;
        client.Email = dto.Email;
        client.Telephone = dto.Telephone;
        client.AdresseLogement = dto.AdresseLogement;
    }

    private static ClientDto ToDto(Client client)
    {
        return new ClientDto
        {
            Id = client.Id,
            Nom = client.Nom,
            Email = client.Email,
            Telephone = client.Telephone,
            AdresseLogement = client.AdresseLogement
        };
    }
}
