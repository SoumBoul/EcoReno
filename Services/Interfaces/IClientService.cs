using EcoReno.Dtos;

namespace EcoReno.Interfaces;

public interface IClientService
{
    Task<List<ClientDto>> GetAllAsync();
    Task<ClientDto?> GetByIdAsync(long id);
    Task<ClientDto> CreateAsync(ClientDto dto);
    Task<ClientDto?> UpdateAsync(long id, ClientDto dto);
}
