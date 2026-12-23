using System.ComponentModel.DataAnnotations;

namespace EcoReno.Dtos;

public class LoginDto
{
    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "L'email est invalide")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    public string MotDePasse { get; set; } = string.Empty;
}