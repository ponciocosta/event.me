using EventMe.Application.Common;
using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EventMe.Application.Tarefas;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record TarefaDto(Guid Id, string Titulo, string Fase, string Prioridade,
    bool Concluida, bool Atrasada, DateOnly? Prazo, Guid EventoId);

// ── Commands / Queries ────────────────────────────────────────────────────────
public record CriarTarefaCommand(string Titulo, FaseTarefa Fase, PrioridadeTarefa Prioridade,
    Guid EventoId, DateOnly? Prazo) : IRequest<TarefaDto>;
public record AtualizarTarefaCommand(Guid Id, string Titulo, PrioridadeTarefa Prioridade,
    DateOnly? Prazo) : IRequest<TarefaDto>;
public record ConcluirTarefaCommand(Guid Id) : IRequest;
public record ReabrirTarefaCommand(Guid Id) : IRequest;
public record RemoverTarefaCommand(Guid Id) : IRequest;
public record ListarTarefasQuery(Guid? EventoId, bool? Concluida, bool? Atrasadas)
    : IRequest<IEnumerable<TarefaDto>>;

// ── Mapper ────────────────────────────────────────────────────────────────────
static file class TarefaMapper
{
    public static TarefaDto ToDto(Tarefa t) =>
        new(t.Id, t.Titulo, t.Fase.ToString(), t.Prioridade.ToString(), t.Concluida, t.Atrasada, t.Prazo, t.EventoId);
}

// ── Handlers ─────────────────────────────────────────────────────────────────
public class CriarTarefaHandler(ITarefaRepository repo) : IRequestHandler<CriarTarefaCommand, TarefaDto>
{
    public async Task<TarefaDto> Handle(CriarTarefaCommand cmd, CancellationToken ct)
    {
        var tarefa = Tarefa.Criar(cmd.Titulo, cmd.Fase, cmd.Prioridade, cmd.EventoId, cmd.Prazo);
        await repo.AdicionarAsync(tarefa, ct);
        await repo.SalvarAsync(ct);
        return TarefaMapper.ToDto(tarefa);
    }
}

public class AtualizarTarefaHandler(ITarefaRepository repo) : IRequestHandler<AtualizarTarefaCommand, TarefaDto>
{
    public async Task<TarefaDto> Handle(AtualizarTarefaCommand cmd, CancellationToken ct)
    {
        var tarefa = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Tarefa não encontrada.");
        tarefa.Atualizar(cmd.Titulo, cmd.Prioridade, cmd.Prazo);
        repo.Atualizar(tarefa);
        await repo.SalvarAsync(ct);
        return TarefaMapper.ToDto(tarefa);
    }
}

public class ConcluirTarefaHandler(ITarefaRepository repo) : IRequestHandler<ConcluirTarefaCommand>
{
    public async Task Handle(ConcluirTarefaCommand cmd, CancellationToken ct)
    {
        var tarefa = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Tarefa não encontrada.");
        tarefa.Concluir();
        repo.Atualizar(tarefa);
        await repo.SalvarAsync(ct);
    }
}

public class ReabrirTarefaHandler(ITarefaRepository repo) : IRequestHandler<ReabrirTarefaCommand>
{
    public async Task Handle(ReabrirTarefaCommand cmd, CancellationToken ct)
    {
        var tarefa = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Tarefa não encontrada.");
        tarefa.Reabrir();
        repo.Atualizar(tarefa);
        await repo.SalvarAsync(ct);
    }
}

public class RemoverTarefaHandler(ITarefaRepository repo) : IRequestHandler<RemoverTarefaCommand>
{
    public async Task Handle(RemoverTarefaCommand cmd, CancellationToken ct)
    {
        var tarefa = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Tarefa não encontrada.");
        repo.Remover(tarefa);
        await repo.SalvarAsync(ct);
    }
}

public class ListarTarefasHandler(ITarefaRepository repo) : IRequestHandler<ListarTarefasQuery, IEnumerable<TarefaDto>>
{
    public async Task<IEnumerable<TarefaDto>> Handle(ListarTarefasQuery q, CancellationToken ct)
    {
        IEnumerable<Tarefa> lista = q.EventoId.HasValue
            ? await repo.ListarPorEventoAsync(q.EventoId.Value, ct)
            : q.Atrasadas == true
                ? await repo.ListarAtrasadasAsync(ct)
                : await repo.ListarAsync(ct);
        if (q.Concluida.HasValue) lista = lista.Where(t => t.Concluida == q.Concluida.Value);
        return lista.Select(TarefaMapper.ToDto);
    }
}

// ── Validators ────────────────────────────────────────────────────────────────
public class CriarTarefaCommandValidator : AbstractValidator<CriarTarefaCommand>
{
    public CriarTarefaCommandValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(300);
        RuleFor(x => x.EventoId).NotEmpty();
    }
}
