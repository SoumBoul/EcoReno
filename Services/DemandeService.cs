using EcoReno.Data;
using EcoReno.Interfaces;
using EcoReno.Models;
using EcoReno.Dtos;
using Microsoft.EntityFrameworkCore;

namespace EcoReno.Services;

public class DemandeService : IDemandeService
{
    private readonly AppDbContext _context;

    public DemandeService(AppDbContext context)
    {
        _context = context;
    }

    // US3 : Consulter et filtrer les demandes
    public async Task<List<DemandeDto>> GetAllAsync(DemandeStatus? statut, TypeRenovation? type)
    {
        var query = _context.Demandes
            .AsNoTracking()
            .AsQueryable();

        if (statut.HasValue)
        {
            query = query.Where(d => d.Status == statut.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(d => d.TypeRenovation == type.Value);
        }

        return await ProjectDemandes(query).ToListAsync();
    }

    // US4 : Consulter les détails d'une demande
    public async Task<DemandeDto?> GetByIdAsync(long id)
    {
        var query = _context.Demandes
            .AsNoTracking()
            .Where(d => d.Id == id);

        return await ProjectDemandes(query).FirstOrDefaultAsync();
    }

   
    // EF Core traduit cette projection en SQL, sans requête par demande.
    private static IQueryable<DemandeDto> ProjectDemandes(IQueryable<Demande> query)
    {
        return query.Select(d => new DemandeDto
        {
            Id = d.Id,
            Reference = d.Reference,
            Description = d.Description,
            TypeRenovation = d.TypeRenovation,
            Status = d.Status,
            MontantEstime = d.MontantEstime,
            DateCreation = d.DateCreation,
            DateMaj = d.DateMaj,
            ClientId = d.ClientId,
            ClientNom = d.Client.Nom,
            EmployeId = d.EmployeId,
            EmployeNom = d.Employe.Nom
        });
    }

    // US2 : Créer une nouvelle demande
    public async Task<DemandeDto> CreateAsync(DemandeDto dto, long employeId)
    {
        if (!dto.ClientId.HasValue || dto.ClientId.Value <= 0)
        {
            throw new ArgumentException("Le client est obligatoire");
        }

        // RG1 : Vérifier que le client existe
        var client = await _context.Clients.FindAsync(dto.ClientId.Value);

        if (client == null)
        {
            throw new ArgumentException("Client introuvable");
        }

        // RG1 : Vérifier que l'employé existe
        var employe = await _context.Utilisateurs.FindAsync(employeId);

        if (employe == null)
        {
            throw new ArgumentException("Employé introuvable");
        }

        if (string.IsNullOrWhiteSpace(dto.Description))
        {
            throw new ArgumentException("Description obligatoire");
        }

        if (dto.Description.Length > 1000)
        {
            throw new ArgumentException("La description ne doit pas dépasser 1000 caractères");
        }

        if (!dto.TypeRenovation.HasValue ||
            !Enum.IsDefined(dto.TypeRenovation.Value))
        {
            throw new ArgumentException("Type de rénovation invalide");
        }

        
        var demande = new Demande
        {
            Reference = $"DEM-{Guid.NewGuid():N}",
            Description = dto.Description,
            TypeRenovation = dto.TypeRenovation.Value,
            Status = DemandeStatus.Recue,
            ClientId = dto.ClientId.Value,
            EmployeId = employeId,
            DateCreation = DateTime.UtcNow,
            DateMaj = DateTime.UtcNow
        };

        _context.Demandes.Add(demande);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(demande.Id))!;
    }

    // US5 : Modifier une demande
    // US6 : Réassigner une demande
    public async Task<DemandeDto?> UpdateAsync(long id,DemandeDto dto,long employeId,bool isAdmin)
    {
        var demande = await _context.Demandes.FindAsync(id);

        if (demande == null)
        {
            return null;
        }

        // RG4 : Un employé modifie uniquement ses demandes
        if (!isAdmin && demande.EmployeId != employeId)
        {
            throw new UnauthorizedAccessException(
                "Vous ne pouvez pas modifier cette demande");
        }

        // Vérifier la description
        if (dto.Description != null &&
            (string.IsNullOrWhiteSpace(dto.Description) || dto.Description.Length > 1000))
        {
            throw new ArgumentException("Description obligatoire (1000 caractères maximum)");
        }

        // Vérifier le type de rénovation
        if (dto.TypeRenovation.HasValue &&
            !Enum.IsDefined(dto.TypeRenovation.Value))
        {
            throw new ArgumentException("Type de rénovation invalide");
        }

        // RG3 : Vérifier la transition du statut
        if (dto.Status.HasValue &&
            dto.Status.Value != demande.Status)
        {
            if (!IsValidTransition(
                demande.Status, dto.Status.Value))
            {
                throw new ArgumentException(
                    "Transition de statut non autorisée");
            }
        }

        var nouveauStatut = dto.Status ?? demande.Status;

        var nouveauMontant =dto.MontantEstime ?? demande.MontantEstime;

        if (nouveauMontant.HasValue &&
            (nouveauMontant.Value <= 0 || nouveauMontant.Value > 10000000))
        {
            throw new ArgumentException(
                "Le montant doit être positif et inférieur ou égal à 10 000 000");
        }

        // RG2 : Montant obligatoire lors de la qualification
        if (nouveauStatut == DemandeStatus.EnQualification &&
            !nouveauMontant.HasValue)
        {
            throw new ArgumentException(
                "Le montant estimé est obligatoire");
        }

        // US6 et RG4 : Seul un admin peut réassigner
        if (dto.EmployeId.HasValue && dto.EmployeId.Value != demande.EmployeId)
        {
            if (!isAdmin)
            {
                throw new UnauthorizedAccessException(
                    "Seul un administrateur peut réassigner une demande");
            }

            // RG1 : Vérifier le nouvel employé
            var nouvelEmploye = await _context.Utilisateurs
                .FindAsync(dto.EmployeId.Value);

            if (nouvelEmploye == null || nouvelEmploye.Role != Role.EMPLOYE)
            {
                throw new ArgumentException(
                    "Employé introuvable");
            }
        }

        // Modifier seulement les champs autorisés.
        // L'identifiant, la référence, le client et la date de création restent inchangés.
        if (dto.Description != null)
        {
            demande.Description = dto.Description;
        }

        if (dto.TypeRenovation.HasValue)
        {
            demande.TypeRenovation = dto.TypeRenovation.Value;
        }

        demande.Status = nouveauStatut;
        demande.MontantEstime = nouveauMontant;

        if (dto.EmployeId.HasValue)
        {
            demande.EmployeId = dto.EmployeId.Value;
        }

        // Actualiser la date de modification
        demande.DateMaj = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(demande.Id);
    }

    // RG3 : Vérifier les transitions autorisées
    private static bool IsValidTransition(
        DemandeStatus currentStatus,
        DemandeStatus newStatus)
    {
        return currentStatus switch
        {
            DemandeStatus.Recue =>
                newStatus == DemandeStatus.EnQualification,

            DemandeStatus.EnQualification =>
                newStatus == DemandeStatus.DevisEnvoye ||
                newStatus == DemandeStatus.Refusee,

            DemandeStatus.DevisEnvoye =>
                newStatus == DemandeStatus.Planifiee ||
                newStatus == DemandeStatus.Refusee,

            DemandeStatus.Planifiee =>
                newStatus == DemandeStatus.Terminee,

            _ => false
        };
    }
}
