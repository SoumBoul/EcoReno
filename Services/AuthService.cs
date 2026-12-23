using EcoReno.Data;
using EcoReno.Interfaces;
using EcoReno.Models;
using EcoReno.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EcoReno.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    // US1 : Authentification de l'utilisateur
    public async Task<TokenDTO?> LoginAsync(LoginDto dto)
    {
        var utilisateur = await _context.Utilisateurs
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (utilisateur == null)
        {
            return null;
        }
        bool isValid = BCrypt.Net.BCrypt.Verify(  dto.MotDePasse,utilisateur.MotDePasse);

        if (!isValid)
        {
            return null;
        }

        // Générer le token JWT
        var token = GenerateToken(utilisateur);

        return new TokenDTO
        {
            Token = token
        };
    }

    // US1 : Génération du token JWT
    private string GenerateToken(Utilisateur utilisateur)
    {
        var secretKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Clé JWT manquante");

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey));

        var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

        // RG4 : Identifier l'utilisateur et son rôle
        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                utilisateur.Id.ToString()),

            new Claim(
                ClaimTypes.Name,
                utilisateur.Nom),

            new Claim(
                ClaimTypes.Email,
                utilisateur.Email),

            new Claim(
                ClaimTypes.Role,
                utilisateur.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler() .WriteToken(token);
    }
}
