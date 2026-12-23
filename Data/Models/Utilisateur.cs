using System.ComponentModel.DataAnnotations;

namespace EcoReno.Models;

public class Utilisateur
{
    public long Id { get; set; }

    [Required]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string MotDePasse { get; set; } = string.Empty;
    public Role Role { get; set; } = Role.EMPLOYE;
    public ICollection<Demande> Demandes { get; set; } = new List<Demande>();
}