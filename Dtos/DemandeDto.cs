using System.ComponentModel.DataAnnotations;
using EcoReno.Models;

namespace EcoReno.Dtos;

public class DemandeDto
{
  
    public long Id { get; set; }
    public string Reference { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
    public DateTime DateMaj { get; set; }
    public string ClientNom { get; set; } = string.Empty;
    public string EmployeNom { get; set; } = string.Empty;

    [Range(1, long.MaxValue, ErrorMessage = "Le client est invalide")]
    public long? ClientId { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [EnumDataType(typeof(TypeRenovation), ErrorMessage = "Type de rénovation invalide")]
    public TypeRenovation? TypeRenovation { get; set; }

    // Champs modifiables selon les règles de gestion.
    [EnumDataType(typeof(DemandeStatus))]
    public DemandeStatus? Status { get; set; }

    [Range(0, 10000000)]
    public decimal? MontantEstime { get; set; }

    [Range(1, long.MaxValue)]
    public long? EmployeId { get; set; }
}
