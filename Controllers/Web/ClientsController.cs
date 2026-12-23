using EcoReno.Interfaces;
using EcoReno.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoReno.Controllers.Web;

[Authorize]
public class ClientsController : Controller
{
    private readonly IClientService _clientService;

   
    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

 
    [HttpGet]
    public async Task<IActionResult> AfficherListeClients()
    {
        var clients = await _clientService.GetAllAsync();

        return View(clients);
    }

    
    [HttpGet]
    public IActionResult CreerClient()
    {
        return View(new ClientDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerClient(ClientDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _clientService.CreateAsync(dto);

                return RedirectToAction(nameof(AfficherListeClients));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        return View(dto);
    }

      [HttpGet]
    public async Task<IActionResult> UpdateClient(long id)
    {
        var client = await _clientService.GetByIdAsync(id);

        if (client == null)
            return NotFound();

        return View(client);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateClient(long id, ClientDto dto)
    {
        if (ModelState.IsValid)
        {
            var client = await _clientService.UpdateAsync(id, dto);

            if (client == null)
                return NotFound();

            return RedirectToAction(nameof(AfficherListeClients));
        }

        dto.Id = id;

        return View(dto);
    }

   
    [HttpGet]
    public async Task<IActionResult> ConsulterClient(long id)
    {
        var client = await _clientService.GetByIdAsync(id);

        if (client == null)
            return NotFound();

        return View(client);
    }
}
