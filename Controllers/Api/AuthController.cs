
using EcoReno.Interfaces;
using EcoReno.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoReno.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // US1 : Authentification de l'utilisateur
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenDTO),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDTO>> Login(LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);

        if (response == null)
        {
            return Unauthorized(new
            {
                code =    "INVALID_CREDENTIALS",
                message = "Email ou mot de passe incorrect"
            });
        }

        return Ok(response);
    }
}
