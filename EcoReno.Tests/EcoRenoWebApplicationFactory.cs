
using EcoReno.Data;
using EcoReno.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace EcoReno.Tests;

public class EcoRenoWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        _connection.Open();

        builder.UseEnvironment("Testing");

        // Configuration JWT réservée aux tests
        builder.UseSetting(
            "Jwt:Key",
            "EcoReno-Test-Only-Key-12345678901234567890");

        builder.UseSetting("Jwt:Issuer", "EcoRenoAPI");
        builder.UseSetting("Jwt:Audience", "EcoRenoClient");

        builder.ConfigureServices(services =>
        {
            // Suppression de la configuration originale
            services.RemoveAll<DbContextOptions<AppDbContext>>();

            services.RemoveAll<
                IDbContextOptionsConfiguration<AppDbContext>>();

            // Configuration de SQLite en mémoire
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Création des tables
        context.Database.EnsureCreated();

        // Création des utilisateurs de test
        context.Utilisateurs.AddRange(
            new Utilisateur
            {
                Id = 1,
                Nom = "Administrateur Test",
                Email = "admin@example.com",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(
                    "AdminTest123!"),
                Role = Role.ADMIN
            },
            new Utilisateur
            {
                Id = 2,
                Nom = "Employe Test",
                Email = "employe@example.com",
                MotDePasse = BCrypt.Net.BCrypt.HashPassword(
                    "EmployeTest123!"),
                Role = Role.EMPLOYE
            });

        // Création d'un client de test
        context.Clients.Add(new Client
        {
            Id = 1,
            Nom = "Client Test",
            Email = "client@example.com",
            AdresseLogement = "10 rue de Test"
        });

        context.SaveChanges();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
