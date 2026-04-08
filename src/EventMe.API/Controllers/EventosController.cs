using EventMe.Application.Eventos;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMe.API.Controllers;

[Authorize]
public class EventosController(IMediator mediator, IClienteRepository clienteRepo) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] StatusEvento? status,
        [FromQuery] Guid? clienteId, [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20, CancellationToken ct = default)
    {
        Guid? filtroClienteId = clienteId;
        Guid? filtroUsuarioId = null;

        // Clientes só veem os próprios eventos (via clienteId, não usuariosAssociados)
        if (PerfilAtual == PerfilUsuario.Cliente)
        {
            var cliente = await clienteRepo.ObterPorUsuarioAsync(UsuarioAtualId, ct);
            filtroClienteId = cliente?.Id;
            filtroUsuarioId = null;
        }

        return Ok(await Mediator.Send(
            new ListarEventosQuery(status, filtroClienteId, filtroUsuarioId, pagina, tamanhoPagina), ct));
    }

    [HttpGet("proximos")]
    public async Task<IActionResult> Proximos([FromQuery] int dias = 90, CancellationToken ct = default) =>
        Ok(await Mediator.Send(new ListarProximosEventosQuery(dias), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct) =>
        Resultado(await Mediator.Send(new ObterEventoPorIdQuery(id), ct));

    [HttpPost]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Criar([FromBody] CriarEventoCommand cmd, CancellationToken ct)
    {
        var result = await Mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarEventoCommand cmd, CancellationToken ct) =>
        Ok(await Mediator.Send(cmd with { Id = id }, ct));

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] StatusEvento novoStatus, CancellationToken ct)
    {
        await Mediator.Send(new AtualizarStatusEventoCommand(id, novoStatus), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/fornecedores")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> AdicionarFornecedor(Guid id,
        [FromBody] AdicionarFornecedorAoEventoCommand cmd, CancellationToken ct)
    {
        await Mediator.Send(cmd with { EventoId = id }, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/fornecedores/{fornecedorId:guid}/pagamento")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> MarcarFornecedorPago(Guid id, Guid fornecedorId, CancellationToken ct)
    {
        await Mediator.Send(new MarcarFornecedorPagoCommand(id, fornecedorId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/usuarios/{usuarioId:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> AssociarUsuario(Guid id, Guid usuarioId, CancellationToken ct)
    {
        await Mediator.Send(new AssociarUsuarioEventoCommand(id, usuarioId), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}/usuarios/{usuarioId:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> DesassociarUsuario(Guid id, Guid usuarioId, CancellationToken ct)
    {
        await Mediator.Send(new DesassociarUsuarioEventoCommand(id, usuarioId), ct);
        return NoContent();
    }
}
