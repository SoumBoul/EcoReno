using EcoReno.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoReno.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
    }

    // Les trois entités du projet
    public DbSet<Demande> Demandes => Set<Demande>();

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // US1 : L'email de l'utilisateur doit être unique
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // US2 : La référence de la demande doit être unique
        modelBuilder.Entity<Demande>()
            .HasIndex(d => d.Reference)
            .IsUnique();

        // Enregistrer les enums sous forme de texte
        modelBuilder.Entity<Demande>()
            .Property(d => d.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Demande>()
            .Property(d => d.TypeRenovation)
            .HasConversion<string>();

        modelBuilder.Entity<Utilisateur>()
            .Property(u => u.Role)
            .HasConversion<string>();

        // RG1 : Relation entre Client et Demande
        modelBuilder.Entity<Demande>()
            .HasOne(d => d.Client)
            .WithMany(c => c.Demandes)
            .HasForeignKey(d => d.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // RG1 : Relation entre Utilisateur et Demande
        modelBuilder.Entity<Demande>()
            .HasOne(d => d.Employe)
            .WithMany(u => u.Demandes)
            .HasForeignKey(d => d.EmployeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}