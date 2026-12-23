using EcoReno.Dtos;

namespace EcoReno.Interfaces;

public interface IAuthService
{
    // US1 : Authentification de l'utilisateur
    Task<TokenDTO?> LoginAsync(LoginDto dto);
}