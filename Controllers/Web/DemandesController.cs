using EcoReno.Interfaces;
using EcoReno.Models;
using EcoReno.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcoReno.Controllers.Web;

[Authorize]
public class DemandesController : Controller
{
    private readonly IDemandeService _demandeService;
    private readonly IClientService _clientService;
    private readonly IUtilisateurService _utilisateurService;

    // Injection de dépendances

    public DemandesController(
        IDemandeService demandeService,
        IClientService clientService,
        IUtilisateurService utilisateurService)
    {
        _demandeService = demandeService;
        _clientService = clientService;
        _utilisateurService = utilisateurService;
    }

    // US3 : Affichage et filtrage des demandes
    [HttpGet]
    public async Task<IActionResult> AfficherListeDemandes(
        DemandeStatus? statut,
        TypeRenovation? type)
    {
        var demandes = await _demandeService
            .GetAllAsync(statut, type);

        return View(demandes);
    }

    // US2 : Affichage du formulaire de création
    [HttpGet]
    public async Task<IActionResult> CreerDemande()
    {
        ViewBag.Clients = await _clientService.GetAllAsync();

        return View(new DemandeDto());
    }

    // US2 : Enregistrement d'une nouvelle demande
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerDemande(DemandeDto dto)
    {
        // RG1 : Récupération de l'utilisateur connecté
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out long employeId))
        {
            return Unauthorized();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _demandeService.CreateAsync(
                    dto, employeId);

                return RedirectToAction(nameof(AfficherListeDemandes));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }


        }

        ViewBag.Clients = await _clientService.GetAllAsync();


        return View(dto);
    }

    // US4 : Consulter le détail d'une demande
    [HttpGet]
    public async Task<IActionResult> AfficherDetailsDemande(long id)
    {
        var demande = await _demandeService.GetByIdAsync(id);

        if (demande == null)
        {
            return NotFound();
        }

        return View(demande);
    }

    // US5 : Affichage du formulaire de modification
    [HttpGet]
    public async Task<IActionResult> ModifierDemande(long id)
    {
        var demande = await _demandeService.GetByIdAsync(id);

        if (demande == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out long employeId))
        {
            return Unauthorized();
        }

        bool isAdmin = User.IsInRole(nameof(Role.ADMIN));

        // RG4 : Vérification des droits
        if (!isAdmin && demande.EmployeId != employeId)
        {
            return Forbid();
        }

        // US6 : Récupération des employés
        if (isAdmin)
        {
            ViewBag.Employes =
                await _utilisateurService.GetEmployesAsync();
        }

        return View(demande);
    }

    // US5 : Enregistrement des modifications
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ModifierDemande(long id, DemandeDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userId, out long employeId))
        {
            return Unauthorized();
        }

        bool isAdmin = User.IsInRole(nameof(Role.ADMIN));

        if (ModelState.IsValid)
        {
            try
            {
                // RG2, RG3 et RG4 
                var demande = await _demandeService.UpdateAsync(
                    id, dto, employeId, isAdmin);

                if (demande == null)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(AfficherDetailsDemande), new { id });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        var demandeActuelle = await _demandeService.GetByIdAsync(id);

        if (demandeActuelle == null)
        {
            return NotFound();
        }

        // RG4 : Vérification des droits
        if (!isAdmin && demandeActuelle.EmployeId != employeId)
        {
            return Forbid();
        }

        // US6 : Recharger les employés en cas d'erreur
        if (isAdmin)
        {
            ViewBag.Employes =
                await _utilisateurService.GetEmployesAsync();
        }

        return View(demandeActuelle);
    }
}
