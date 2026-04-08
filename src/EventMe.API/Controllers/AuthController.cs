using EventMe.Application.Auth;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventMe.API.Controllers;

public class AuthController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginCommand cmd, CancellationToken ct)
    {
        var result = await Mediator.Send(cmd, ct);
        var claims = new List<Claim>
        {
            new("sub", result.Id.ToString()),
            new(ClaimTypes.Name, result.Nome),
            new(ClaimTypes.Email, result.Email),
            new(ClaimTypes.Role, result.Perfil),
            new("perfil", result.Perfil)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
        return Ok(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpPost("esqueceu-senha")]
    [AllowAnonymous]
    public async Task<IActionResult> EsqueceuSenha([FromBody] EsqueceuSenhaCommand cmd, CancellationToken ct)
    {
        await Mediator.Send(cmd, ct);
        // Sempre retorna 200 para não revelar se o e-mail existe
        return Ok(new { mensagem = "Se o e-mail estiver cadastrado, você receberá as instruções em breve." });
    }

    [HttpPatch("trocar-senha-obrigatorio")]
    [Authorize]
    public async Task<IActionResult> TrocarSenhaObrigatorio([FromBody] TrocarSenhaObrigatorioCommand cmd, CancellationToken ct)
    {
        await Mediator.Send(cmd with { UsuarioId = UsuarioAtualId }, ct);
        return NoContent();
    }
}
