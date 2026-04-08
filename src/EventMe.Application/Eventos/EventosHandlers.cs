using EventMe.Application.Common;
using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EventMe.Application.Eventos;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record EventoResumoDto(Guid Id, string Nome, string Tipo, string Status,
    DateOnly DataEvento, string LocalNome, Guid ClienteId, string NomeCliente,
    int TarefasConcluidas, int TotalTarefas, double ProgressoChecklist);

public record EventoFornecedorDto(Guid Id, Guid FornecedorId, string NomeFornecedor,
    string Categoria, decimal ValorContratado, string StatusPagamento, DateOnly? DataContrato);

public record EventoDetalheDto(Guid Id, string Nome, string Tipo, string Status,
    DateOnly DataEvento, TimeOnly HorarioInicio, string LocalNome, string LocalEndereco,
    int TotalConvidados, string? Observacoes, Guid ClienteId, string NomeCliente,
    List<Guid> UsuariosAssociados, List<EventoFornecedorDto> Fornecedores,
    int TarefasConcluidas, int TotalTarefas, double ProgressoChecklist);

// ── Commands / Queries ────────────────────────────────────────────────────────
public record CriarEventoCommand(string Nome, TipoEvento Tipo, DateOnly DataEvento,
    TimeOnly HorarioInicio, string LocalNome, string LocalEndereco,
    int TotalConvidados, Guid ClienteId, string? Observacoes) : IRequest<EventoDetalheDto>;
public record AtualizarEventoCommand(Guid Id, string Nome, TipoEvento Tipo, DateOnly DataEvento,
    TimeOnly HorarioInicio, string LocalNome, string LocalEndereco,
    int TotalConvidados, string? Observacoes) : IRequest<EventoDetalheDto>;
public record AtualizarStatusEventoCommand(Guid Id, StatusEvento NovoStatus) : IRequest;
public record AdicionarFornecedorAoEventoCommand(Guid EventoId, Guid FornecedorId,
    decimal ValorContratado, DateOnly? DataContrato, string? Observacoes) : IRequest;
public record MarcarFornecedorPagoCommand(Guid EventoId, Guid FornecedorId) : IRequest;
public record AssociarUsuarioEventoCommand(Guid EventoId, Guid UsuarioId) : IRequest;
public record DesassociarUsuarioEventoCommand(Guid EventoId, Guid UsuarioId) : IRequest;
public record ListarEventosQuery(StatusEvento? Status, Guid? ClienteId, Guid? UsuarioId,
    int Pagina = 1, int TamanhoPagina = 20) : IRequest<PagedResult<EventoResumoDto>>;
public record ObterEventoPorIdQuery(Guid Id) : IRequest<EventoDetalheDto?>;
public record ListarProximosEventosQuery(int Dias = 90) : IRequest<IEnumerable<EventoResumoDto>>;

// ── Handlers ─────────────────────────────────────────────────────────────────
public class CriarEventoHandler(IEventoRepository repo, IClienteRepository clienteRepo)
    : IRequestHandler<CriarEventoCommand, EventoDetalheDto>
{
    public async Task<EventoDetalheDto> Handle(CriarEventoCommand cmd, CancellationToken ct)
    {
        var cliente = await clienteRepo.ObterPorIdAsync(cmd.ClienteId, ct)
            ?? throw new NotFoundException("Cliente não encontrado.");
        var evento = Evento.Criar(cmd.Nome, cmd.Tipo, cmd.DataEvento, cmd.HorarioInicio,
            cmd.LocalNome, cmd.LocalEndereco, cmd.TotalConvidados, cmd.ClienteId, cmd.Observacoes);
        await repo.AdicionarAsync(evento, ct);
        await repo.SalvarAsync(ct);
        return EventoHelper.BuildDetalhe(evento, cliente, [], 0, 0);
    }
}

public class AtualizarEventoHandler(IEventoRepository repo, IClienteRepository clienteRepo,
    IEventoFornecedorRepository efRepo, IFornecedorRepository fornRepo, ITarefaRepository tarefaRepo)
    : IRequestHandler<AtualizarEventoCommand, EventoDetalheDto>
{
    public async Task<EventoDetalheDto> Handle(AtualizarEventoCommand cmd, CancellationToken ct)
    {
        var evento = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Evento não encontrado.");
        var cliente = await clienteRepo.ObterPorIdAsync(evento.ClienteId, ct)!;
        evento.Atualizar(cmd.Nome, cmd.Tipo, cmd.DataEvento, cmd.HorarioInicio,
            cmd.LocalNome, cmd.LocalEndereco, cmd.TotalConvidados, cmd.Observacoes);
        repo.Atualizar(evento);
        await repo.SalvarAsync(ct);
        var efs = await efRepo.ListarPorEventoAsync(evento.Id, ct);
        var fornDtos = await EventoHelper.BuildFornecedoresAsync(efs, fornRepo, ct);
        var tarefas = await tarefaRepo.ListarPorEventoAsync(evento.Id, ct);
        return EventoHelper.BuildDetalhe(evento, cliente!, fornDtos, tarefas.Count(t => t.Concluida), tarefas.Count());
    }
}

public class AtualizarStatusEventoHandler(IEventoRepository repo)
    : IRequestHandler<AtualizarStatusEventoCommand>
{
    public async Task Handle(AtualizarStatusEventoCommand cmd, CancellationToken ct)
    {
        var evento = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Evento não encontrado.");
        evento.AtualizarStatus(cmd.NovoStatus);
        repo.Atualizar(evento);
        await repo.SalvarAsync(ct);
    }
}

public class AdicionarFornecedorAoEventoHandler(IEventoRepository eventoRepo,
    IFornecedorRepository fornRepo, IEventoFornecedorRepository efRepo)
    : IRequestHandler<AdicionarFornecedorAoEventoCommand>
{
    public async Task Handle(AdicionarFornecedorAoEventoCommand cmd, CancellationToken ct)
    {
        _ = await eventoRepo.ObterPorIdAsync(cmd.EventoId, ct) ?? throw new NotFoundException("Evento não encontrado.");
        _ = await fornRepo.ObterPorIdAsync(cmd.FornecedorId, ct) ?? throw new NotFoundException("Fornecedor não encontrado.");
        if (await efRepo.ObterAsync(cmd.EventoId, cmd.FornecedorId, ct) is not null)
            throw new ConflictException("Fornecedor já vinculado a este evento.");
        var ef = EventoFornecedor.Criar(cmd.EventoId, cmd.FornecedorId,
            cmd.ValorContratado, cmd.DataContrato, cmd.Observacoes);
        await efRepo.AdicionarAsync(ef, ct);
        await efRepo.SalvarAsync(ct);
    }
}

public class MarcarFornecedorPagoHandler(IEventoFornecedorRepository repo)
    : IRequestHandler<MarcarFornecedorPagoCommand>
{
    public async Task Handle(MarcarFornecedorPagoCommand cmd, CancellationToken ct)
    {
        var ef = await repo.ObterAsync(cmd.EventoId, cmd.FornecedorId, ct)
            ?? throw new NotFoundException("Vínculo evento-fornecedor não encontrado.");
        ef.MarcarPago();
        repo.Atualizar(ef);
        await repo.SalvarAsync(ct);
    }
}

public class AssociarUsuarioEventoHandler(IEventoRepository repo)
    : IRequestHandler<AssociarUsuarioEventoCommand>
{
    public async Task Handle(AssociarUsuarioEventoCommand cmd, CancellationToken ct)
    {
        var evento = await repo.ObterPorIdAsync(cmd.EventoId, ct) ?? throw new NotFoundException("Evento não encontrado.");
        evento.AssociarUsuario(cmd.UsuarioId);
        repo.Atualizar(evento);
        await repo.SalvarAsync(ct);
    }
}

public class DesassociarUsuarioEventoHandler(IEventoRepository repo)
    : IRequestHandler<DesassociarUsuarioEventoCommand>
{
    public async Task Handle(DesassociarUsuarioEventoCommand cmd, CancellationToken ct)
    {
        var evento = await repo.ObterPorIdAsync(cmd.EventoId, ct) ?? throw new NotFoundException("Evento não encontrado.");
        evento.DesassociarUsuario(cmd.UsuarioId);
        repo.Atualizar(evento);
        await repo.SalvarAsync(ct);
    }
}

public class ListarEventosHandler(IEventoRepository repo, IClienteRepository clienteRepo, ITarefaRepository tarefaRepo)
    : IRequestHandler<ListarEventosQuery, PagedResult<EventoResumoDto>>
{
    public async Task<PagedResult<EventoResumoDto>> Handle(ListarEventosQuery q, CancellationToken ct)
    {
        IEnumerable<Evento> lista = q.UsuarioId.HasValue
            ? await repo.ListarPorUsuarioAssociadoAsync(q.UsuarioId.Value, ct)
            : q.Status.HasValue
                ? await repo.ListarPorStatusAsync(q.Status.Value, ct)
                : q.ClienteId.HasValue
                    ? await repo.ListarPorClienteAsync(q.ClienteId.Value, ct)
                    : await repo.ListarAsync(ct);

        var clientes = (await clienteRepo.ListarAsync(ct)).ToDictionary(c => c.Id);
        var total = lista.Count();
        var items = lista.OrderByDescending(e => e.DataEvento)
            .Skip((q.Pagina - 1) * q.TamanhoPagina).Take(q.TamanhoPagina)
            .Select(e =>
            {
                clientes.TryGetValue(e.ClienteId, out var c);
                return new EventoResumoDto(e.Id, e.Nome, e.Tipo.ToString(), e.Status.ToString(),
                    e.DataEvento, e.LocalNome, e.ClienteId, c?.NomeCompleto ?? "-",
                    e.TarefasConcluidas, e.TotalTarefas, e.ProgressoChecklist);
            });
        return new PagedResult<EventoResumoDto> { Items = items, Total = total, Pagina = q.Pagina, TamanhoPagina = q.TamanhoPagina };
    }
}

public class ObterEventoPorIdHandler(IEventoRepository repo, IClienteRepository clienteRepo,
    IEventoFornecedorRepository efRepo, IFornecedorRepository fornRepo, ITarefaRepository tarefaRepo)
    : IRequestHandler<ObterEventoPorIdQuery, EventoDetalheDto?>
{
    public async Task<EventoDetalheDto?> Handle(ObterEventoPorIdQuery q, CancellationToken ct)
    {
        var evento = await repo.ObterPorIdAsync(q.Id, ct);
        if (evento is null) return null;
        var cliente = await clienteRepo.ObterPorIdAsync(evento.ClienteId, ct);
        var efs = await efRepo.ListarPorEventoAsync(evento.Id, ct);
        var fornDtos = await EventoHelper.BuildFornecedoresAsync(efs, fornRepo, ct);
        var tarefas = await tarefaRepo.ListarPorEventoAsync(evento.Id, ct);
        return EventoHelper.BuildDetalhe(evento, cliente!, fornDtos, tarefas.Count(t => t.Concluida), tarefas.Count());
    }
}

public class ListarProximosEventosHandler(IEventoRepository repo, IClienteRepository clienteRepo)
    : IRequestHandler<ListarProximosEventosQuery, IEnumerable<EventoResumoDto>>
{
    public async Task<IEnumerable<EventoResumoDto>> Handle(ListarProximosEventosQuery q, CancellationToken ct)
    {
        var eventos = await repo.ListarProximosAsync(q.Dias, ct);
        var clientes = (await clienteRepo.ListarAsync(ct)).ToDictionary(c => c.Id);
        return eventos.Select(e =>
        {
            clientes.TryGetValue(e.ClienteId, out var c);
            return new EventoResumoDto(e.Id, e.Nome, e.Tipo.ToString(), e.Status.ToString(),
                e.DataEvento, e.LocalNome, e.ClienteId, c?.NomeCompleto ?? "-", 0, 0, 0);
        });
    }
}

// ── Helpers ───────────────────────────────────────────────────────────────────
static file class EventoHelper
{
    public static EventoDetalheDto BuildDetalhe(Evento e, Cliente? c, List<EventoFornecedorDto> forn,
        int concluidas, int total) =>
        new(e.Id, e.Nome, e.Tipo.ToString(), e.Status.ToString(), e.DataEvento, e.HorarioInicio,
            e.LocalNome, e.LocalEndereco, e.TotalConvidados, e.Observacoes, e.ClienteId,
            c?.NomeCompleto ?? "-", e.UsuariosAssociados, forn, concluidas, total,
            total == 0 ? 0 : (double)concluidas / total * 100);

    public static async Task<List<EventoFornecedorDto>> BuildFornecedoresAsync(
        IEnumerable<EventoFornecedor> efs, IFornecedorRepository fornRepo, CancellationToken ct)
    {
        var result = new List<EventoFornecedorDto>();
        foreach (var ef in efs)
        {
            var f = await fornRepo.ObterPorIdAsync(ef.FornecedorId, ct);
            if (f is not null)
                result.Add(new EventoFornecedorDto(ef.Id, ef.FornecedorId, f.Nome, f.Categoria.ToString(),
                    ef.ValorContratado, ef.StatusPagamento.ToString(), ef.DataContrato));
        }
        return result;
    }
}

// ── Validators ────────────────────────────────────────────────────────────────
public class CriarEventoCommandValidator : AbstractValidator<CriarEventoCommand>
{
    public CriarEventoCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(300);
        RuleFor(x => x.ClienteId).NotEmpty();
        RuleFor(x => x.LocalNome).NotEmpty().MaximumLength(300);
        RuleFor(x => x.TotalConvidados).GreaterThanOrEqualTo(0);
    }
}
