using EventMe.Application.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMe.API.Controllers;

[Authorize]
public class UsuariosController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await Mediator.Send(new ListarUsuariosQuery(), ct));

    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct) =>
        Resultado(await Mediator.Send(new ObterUsuarioPorIdQuery(UsuarioAtualId), ct));

    [HttpPost]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Criar([FromBody] CriarUsuarioCommand cmd, CancellationToken ct)
    {
        var result = await Mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(Me), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarUsuarioCommand cmd, CancellationToken ct) =>
        Ok(await Mediator.Send(cmd with { Id = id }, ct));

    [HttpPatch("{id:guid}/ativo")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> AtualizarAtivo(Guid id, [FromBody] bool ativo, CancellationToken ct)
    {
        await Mediator.Send(new AtualizarAtivoUsuarioCommand(id, ativo), ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/senha-reset")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> ResetSenha(Guid id, [FromBody] string novaSenha, CancellationToken ct)
    {
        await Mediator.Send(new ResetSenhaAdminCommand(id, novaSenha), ct);
        return NoContent();
    }

    [HttpPatch("me/senha")]
    public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaCommand cmd, CancellationToken ct)
    {
        await Mediator.Send(cmd with { UsuarioId = UsuarioAtualId }, ct);
        return NoContent();
    }
}
