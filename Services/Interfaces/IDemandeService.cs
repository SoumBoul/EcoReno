using EcoReno.Models;
using EcoReno.Dtos;

namespace EcoReno.Interfaces;

public interface IDemandeService
{
    // US3 : Lister et filtrer les demandes
    Task<List<DemandeDto>> GetAllAsync(DemandeStatus? statut, TypeRenovation? type);

    // US4 : Consulter le détail d'une demande
    Task<DemandeDto?> GetByIdAsync(long id);

    // US2 : Créer une demande
    // RG1 : Associer un client et un employé
    Task<DemandeDto> CreateAsync(DemandeDto dto, long employeId);

    // US5 : Modifier une demande
    // US6 : Réassigner une demande
    // RG2 : Gestion du montant estimé
    // RG3 : Respect du workflow
    // RG4 : Contrôle des droits d'accès
    Task<DemandeDto?> UpdateAsync(long id, DemandeDto dto, long employeId, bool isAdmin);
}
