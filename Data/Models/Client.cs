using System.ComponentModel.DataAnnotations;

namespace EcoReno.Models;

public class Client
{
    public long Id { get; set; }

    [Required]
    public string Nom { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Telephone { get; set; }

    [Required]
    public string AdresseLogement { get; set; } = string.Empty;

    // RG1 : Un client peut avoir plusieurs demandes
    public ICollection<Demande> Demandes { get; set; }= new List<Demande>();
}