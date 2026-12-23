using EcoReno.Interfaces;
using EcoReno.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace EcoReno.Controllers.Web;

public class CompteController : Controller
{
    private readonly IAuthService _authService;

    // Injection de dépendances
    public CompteController(IAuthService authService)
    {
        _authService = authService;
    }

    // US1 : Affichage de la page de connexion
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // US1 : Traitement du formulaire de connexion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        // Vérification des données saisies
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        // Vérification des identifiants
        var response = await _authService.LoginAsync(dto);

        if (response == null)
        {
            ModelState.AddModelError(
                "", "Email ou mot de passe incorrect");

            return View(dto);
        }

        // US1 : Conservation sécurisée du JWT
        Response.Cookies.Append("AccessToken", response.Token,new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            });



        return RedirectToAction(nameof(DemandesController.AfficherListeDemandes), "Demandes");
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("AccessToken");

        return RedirectToAction(nameof(Login));
    }
}
