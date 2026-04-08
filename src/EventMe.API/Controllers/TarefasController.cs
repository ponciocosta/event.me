using EventMe.Application.Tarefas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMe.API.Controllers;

[Authorize]
public class TarefasController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? eventoId,
        [FromQuery] bool? concluida, [FromQuery] bool? atrasadas, CancellationToken ct = default) =>
        Ok(await Mediator.Send(new ListarTarefasQuery(eventoId, concluida, atrasadas), ct));

    [HttpPost]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Criar([FromBody] CriarTarefaCommand cmd, CancellationToken ct)
    {
        var result = await Mediator.Send(cmd, ct);
        return Created($"/api/tarefas/{result.Id}", result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarTarefaCommand cmd, CancellationToken ct) =>
        Ok(await Mediator.Send(cmd with { Id = id }, ct));

    [HttpPatch("{id:guid}/concluir")]
    public async Task<IActionResult> Concluir(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new ConcluirTarefaCommand(id), ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/reabrir")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Reabrir(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new ReabrirTarefaCommand(id), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new RemoverTarefaCommand(id), ct);
        return NoContent();
    }
}
