using EventMe.Application.Fornecedores;
using EventMe.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMe.API.Controllers;

[Authorize]
public class FornecedoresController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] CategoriaFornecedor? categoria,
        [FromQuery] string? busca, [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20, CancellationToken ct = default) =>
        Ok(await Mediator.Send(new ListarFornecedoresQuery(categoria, busca, pagina, tamanhoPagina), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken ct) =>
        Resultado(await Mediator.Send(new ObterFornecedorPorIdQuery(id), ct));

    [HttpPost]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Criar([FromBody] CriarFornecedorCommand cmd, CancellationToken ct)
    {
        var result = await Mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(ObterPorId), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarFornecedorCommand cmd, CancellationToken ct) =>
        Ok(await Mediator.Send(cmd with { Id = id }, ct));

    [HttpPatch("{id:guid}/avaliacao")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> AtualizarAvaliacao(Guid id, [FromBody] decimal nota, CancellationToken ct)
    {
        await Mediator.Send(new AtualizarAvaliacaoFornecedorCommand(id, nota), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Remover(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new RemoverFornecedorCommand(id), ct);
        return NoContent();
    }
}
