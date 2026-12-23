using EcoReno.Interfaces;
using EcoReno.Models;
using EcoReno.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EcoReno.Controllers.Api;

[ApiController]
[Route("api/demandes")]
[Authorize]
public class DemandesController : ControllerBase
{
    private readonly IDemandeService _demandeService;

    public DemandesController(IDemandeService demandeService)
    {
        _demandeService = demandeService;
    }

    // US3 : Consulter et filtrer les demandes
    [HttpGet]
    [ProducesResponseType(typeof(List<DemandeDto>),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<DemandeDto>>> GetDemandes([FromQuery] DemandeStatus? statut,[FromQuery] TypeRenovation? type)
    {
        var demandes = await _demandeService .GetAllAsync(statut, type);

        return Ok(demandes);
    }

    // US4 : Consulter les détails d'une demande
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(DemandeDto),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DemandeDto>> GetDemande(long id)
    {
        var demande = await _demandeService.GetByIdAsync(id);

        if (demande == null)
        {
            return NotFound(new
            {
                code = "DEMANDE_NOT_FOUND",
                message = "Demande introuvable"
            });
        }

        return Ok(demande);
    }

    // US2 : Créer une demande
    // RG1 : Associer un client et un employé
    [HttpPost]
    [ProducesResponseType(typeof(DemandeDto),StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<DemandeDto>> CreateDemande( DemandeDto dto)
    {
        if (!long.TryParse( User.FindFirstValue(ClaimTypes.NameIdentifier), out long employeId))
        {
            return Unauthorized();
        }

        try
        {
            var demande = await _demandeService.CreateAsync(dto, employeId);

            return CreatedAtAction(
                nameof(GetDemande),
                new { id = demande.Id },
                demande);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "INVALID_DEMANDE",
                message = ex.Message
            });
        }
    }

    // US5 : Modifier une demande
    // US6 : Réassigner une demande
    // RG2, RG3 et RG4
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(DemandeDto),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DemandeDto>> UpdateDemande(long id, DemandeDto dto)
    {
        if (!long.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out long employeId))
        {
            return Unauthorized();
        }

        bool isAdmin = User.IsInRole(nameof(Role.ADMIN));

        try
        {
            var demande = await _demandeService.UpdateAsync(id, dto, employeId, isAdmin);

            if (demande == null)
            {
                return NotFound(new
                {
                    code = "DEMANDE_NOT_FOUND",
                    message = "Demande introuvable"
                });
            }

            return Ok(demande);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new
            {
                code = "FORBIDDEN",
                message = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "INVALID_DEMANDE",
                message = ex.Message
            });
        }
    }
}
