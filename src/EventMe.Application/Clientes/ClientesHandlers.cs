using EventMe.Application.Common;
using EventMe.Domain.Entities;
using EventMe.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EventMe.Application.Clientes;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record ClienteResumoDto(Guid Id, string NomeCompleto, string Email, string Telefone, DateOnly? DataCasamento);
public record ClienteDetalheDto(Guid Id, string NomeContratante, string NomeConjuge, string NomeCompleto,
    string Email, string Telefone, DateOnly? DataCasamento, Guid UsuarioResponsavelId, DateTime CriadoEm);

// ── Commands / Queries ────────────────────────────────────────────────────────
public record CriarClienteCommand(string NomeContratante, string NomeConjuge,
    string Email, string Telefone, Guid UsuarioResponsavelId) : IRequest<ClienteDetalheDto>;
public record AtualizarClienteCommand(Guid Id, string NomeContratante, string NomeConjuge,
    string Email, string Telefone, DateOnly? DataCasamento, Guid? UsuarioResponsavelId) : IRequest<ClienteDetalheDto>;
public record RemoverClienteCommand(Guid Id) : IRequest;
public record ListarClientesQuery(string? Busca, int Pagina = 1, int TamanhoPagina = 20)
    : IRequest<PagedResult<ClienteResumoDto>>;
public record ObterClientePorIdQuery(Guid Id) : IRequest<ClienteDetalheDto?>;

// ── Mapper ────────────────────────────────────────────────────────────────────
static file class ClienteMapper
{
    public static ClienteResumoDto ToResumo(Cliente c) =>
        new(c.Id, c.NomeCompleto, c.Email, c.Telefone, c.DataCasamento);
    public static ClienteDetalheDto ToDetalhe(Cliente c) =>
        new(c.Id, c.NomeContratante, c.NomeConjuge, c.NomeCompleto,
            c.Email, c.Telefone, c.DataCasamento, c.UsuarioResponsavelId, c.CriadoEm);
}

// ── Handlers ─────────────────────────────────────────────────────────────────
public class CriarClienteHandler(IClienteRepository repo) : IRequestHandler<CriarClienteCommand, ClienteDetalheDto>
{
    public async Task<ClienteDetalheDto> Handle(CriarClienteCommand cmd, CancellationToken ct)
    {
        if (await repo.EmailExisteAsync(cmd.Email, ct))
            throw new ConflictException("E-mail já cadastrado.");
        var cliente = Cliente.Criar(cmd.NomeContratante, cmd.NomeConjuge, cmd.Email, cmd.Telefone, cmd.UsuarioResponsavelId);
        await repo.AdicionarAsync(cliente, ct);
        await repo.SalvarAsync(ct);
        return ClienteMapper.ToDetalhe(cliente);
    }
}

public class AtualizarClienteHandler(IClienteRepository repo) : IRequestHandler<AtualizarClienteCommand, ClienteDetalheDto>
{
    public async Task<ClienteDetalheDto> Handle(AtualizarClienteCommand cmd, CancellationToken ct)
    {
        var cliente = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Cliente não encontrado.");
        if (!cliente.Email.Equals(cmd.Email, StringComparison.OrdinalIgnoreCase) &&
            await repo.EmailExisteAsync(cmd.Email, ct))
            throw new ConflictException("E-mail já em uso.");
        cliente.Atualizar(cmd.NomeContratante, cmd.NomeConjuge, cmd.Email, cmd.Telefone);
        if (cmd.DataCasamento.HasValue) cliente.DefinirDataCasamento(cmd.DataCasamento.Value);
        if (cmd.UsuarioResponsavelId.HasValue && cmd.UsuarioResponsavelId.Value != Guid.Empty)
            cliente.VincularUsuario(cmd.UsuarioResponsavelId.Value);
        repo.Atualizar(cliente);
        await repo.SalvarAsync(ct);
        return ClienteMapper.ToDetalhe(cliente);
    }
}

public class RemoverClienteHandler(IClienteRepository repo) : IRequestHandler<RemoverClienteCommand>
{
    public async Task Handle(RemoverClienteCommand cmd, CancellationToken ct)
    {
        var cliente = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Cliente não encontrado.");
        repo.Remover(cliente);
        await repo.SalvarAsync(ct);
    }
}

public class ListarClientesHandler(IClienteRepository repo)
    : IRequestHandler<ListarClientesQuery, PagedResult<ClienteResumoDto>>
{
    public async Task<PagedResult<ClienteResumoDto>> Handle(ListarClientesQuery q, CancellationToken ct)
    {
        var todos = await repo.ListarAsync(ct);
        if (!string.IsNullOrWhiteSpace(q.Busca))
        {
            var t = q.Busca.ToLowerInvariant();
            todos = todos.Where(c => c.NomeCompleto.ToLowerInvariant().Contains(t) || c.Email.Contains(t));
        }
        var total = todos.Count();
        var items = todos.Skip((q.Pagina - 1) * q.TamanhoPagina).Take(q.TamanhoPagina).Select(ClienteMapper.ToResumo);
        return new PagedResult<ClienteResumoDto> { Items = items, Total = total, Pagina = q.Pagina, TamanhoPagina = q.TamanhoPagina };
    }
}

public class ObterClientePorIdHandler(IClienteRepository repo) : IRequestHandler<ObterClientePorIdQuery, ClienteDetalheDto?>
{
    public async Task<ClienteDetalheDto?> Handle(ObterClientePorIdQuery q, CancellationToken ct)
    {
        var c = await repo.ObterPorIdAsync(q.Id, ct);
        return c is null ? null : ClienteMapper.ToDetalhe(c);
    }
}

// ── Validators ────────────────────────────────────────────────────────────────
public class CriarClienteCommandValidator : AbstractValidator<CriarClienteCommand>
{
    public CriarClienteCommandValidator()
    {
        RuleFor(x => x.NomeContratante).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NomeConjuge).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Telefone).NotEmpty().MaximumLength(50);
    }
}
