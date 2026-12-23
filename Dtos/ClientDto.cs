using System.ComponentModel.DataAnnotations;

namespace EcoReno.Dtos;

public class ClientDto
{
   
    public long? Id { get; internal set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "L'email est invalide")]
    public string Email { get; set; } = string.Empty;

    public string? Telephone { get; set; }

    [Required(ErrorMessage = "L'adresse est obligatoire")]
    public string AdresseLogement { get; set; } = string.Empty;
}
