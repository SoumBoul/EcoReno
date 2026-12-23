using System.ComponentModel.DataAnnotations;

namespace EcoReno.Models;

public class Demande
{
    public long Id { get; set; }

    [Required]
    public string Reference { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire")]
    public string Description { get; set; } = string.Empty;

    public TypeRenovation TypeRenovation { get; set; }

    public DemandeStatus Status { get; set; } = DemandeStatus.Recue;

    // RG2 : Montant estimé lors de la qualification
    public decimal? MontantEstime { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public DateTime DateMaj { get; set; } = DateTime.UtcNow;

    // RG1 : Relation obligatoire avec le client
    public long ClientId { get; set; }

    public Client Client { get; set; } = null!;

    // RG1 : Relation obligatoire avec l'employé
    public long EmployeId { get; set; }

    public Utilisateur Employe { get; set; } = null!;
}