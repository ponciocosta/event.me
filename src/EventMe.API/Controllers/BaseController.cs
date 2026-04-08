using EventMe.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventMe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController(IMediator mediator) : ControllerBase
{
    protected readonly IMediator Mediator = mediator;

    protected Guid UsuarioAtualId =>
        Guid.TryParse(User.FindFirstValue("sub"), out var id) ? id : Guid.Empty;

    protected PerfilUsuario? PerfilAtual =>
        Enum.TryParse<PerfilUsuario>(User.FindFirstValue("perfil"), out var p) ? p : null;

    protected IActionResult Resultado<T>(T? valor, string mensagem = "Não encontrado.") =>
        valor is null ? NotFound(new { mensagem }) : Ok(valor);
}
