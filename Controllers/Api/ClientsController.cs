using EcoReno.Interfaces;
using EcoReno.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoReno.Controllers.Api;

[ApiController]
[Route("api/clients")]
[Authorize]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    // US2 : Consulter les clients existants
    [HttpGet]
    [ProducesResponseType(typeof(List<ClientDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ClientDto>>> GetClients()
    {
        var clients = await _clientService.GetAllAsync();

        return Ok(clients);
    }

    // US2 et RG1 : Créer un client
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ClientDto>> CreateClient( ClientDto dto)
    {
        try
        {
            var client = await _clientService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "INVALID_CLIENT",
                message = ex.Message
            });
        }
    }

    // Modifier un client existant
    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClientDto>> UpdateClient(long id, ClientDto dto)
    {
        var client = await _clientService.UpdateAsync(id, dto);

        if (client == null)
        {
            return NotFound();
        }

        return Ok(client);
    }



    [HttpGet("{id:long}")]
    public async Task<ActionResult<ClientDto>> GetClientById(long id)
    {
        var client = await _clientService.GetByIdAsync(id);

        if (client == null)
        {
            return NotFound();
        }

        return Ok(client);
    }

}
