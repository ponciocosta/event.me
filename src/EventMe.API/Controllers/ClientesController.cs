using EventMe.Application.Clientes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMe.API.Controllers;

[Authorize]
public class ClientesController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? busca,
        [FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 20, CancellationToken ct = default) =>
        Ok(await Mediator.Send(new ListarClientesQuery(busca, pagina, tamanhoPagina), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct) =>
        Resultado(await Mediator.Send(new ObterClientePorIdQuery(id), ct));

    [HttpPost]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Criar([FromBody] CriarClienteCommand cmd, CancellationToken ct)
    {
        var result = await Mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarClienteCommand cmd, CancellationToken ct) =>
        Ok(await Mediator.Send(cmd with { Id = id }, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new RemoverClienteCommand(id), ct);
        return NoContent();
    }
}
