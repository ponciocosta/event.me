using EventMe.Application.Common;
using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace EventMe.Application.Fornecedores;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record FornecedorDto(Guid Id, string Nome, string Categoria, string ContatoNome,
    string Telefone, string Email, decimal Avaliacao, string? Observacoes);

// ── Commands / Queries ────────────────────────────────────────────────────────
public record CriarFornecedorCommand(string Nome, CategoriaFornecedor Categoria,
    string ContatoNome, string Telefone, string Email, string? Observacoes) : IRequest<FornecedorDto>;
public record AtualizarFornecedorCommand(Guid Id, string Nome, CategoriaFornecedor Categoria,
    string ContatoNome, string Telefone, string Email, string? Observacoes) : IRequest<FornecedorDto>;
public record AtualizarAvaliacaoFornecedorCommand(Guid Id, decimal Nota) : IRequest;
public record RemoverFornecedorCommand(Guid Id) : IRequest;
public record ListarFornecedoresQuery(CategoriaFornecedor? Categoria, string? Busca,
    int Pagina = 1, int TamanhoPagina = 20) : IRequest<PagedResult<FornecedorDto>>;
public record ObterFornecedorPorIdQuery(Guid Id) : IRequest<FornecedorDto?>;

// ── Mapper ────────────────────────────────────────────────────────────────────
static file class FornecedorMapper
{
    public static FornecedorDto ToDto(Fornecedor f) =>
        new(f.Id, f.Nome, f.Categoria.ToString(), f.ContatoNome, f.Telefone, f.Email, f.Avaliacao, f.Observacoes);
}

// ── Handlers ─────────────────────────────────────────────────────────────────
public class CriarFornecedorHandler(IFornecedorRepository repo) : IRequestHandler<CriarFornecedorCommand, FornecedorDto>
{
    public async Task<FornecedorDto> Handle(CriarFornecedorCommand cmd, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(cmd.Email) && await repo.EmailExisteAsync(cmd.Email, ct))
            throw new ConflictException("E-mail de fornecedor já cadastrado.");
        var f = Fornecedor.Criar(cmd.Nome, cmd.Categoria, cmd.ContatoNome, cmd.Telefone, cmd.Email, cmd.Observacoes);
        await repo.AdicionarAsync(f, ct);
        await repo.SalvarAsync(ct);
        return FornecedorMapper.ToDto(f);
    }
}

public class AtualizarFornecedorHandler(IFornecedorRepository repo) : IRequestHandler<AtualizarFornecedorCommand, FornecedorDto>
{
    public async Task<FornecedorDto> Handle(AtualizarFornecedorCommand cmd, CancellationToken ct)
    {
        var f = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Fornecedor não encontrado.");
        f.Atualizar(cmd.Nome, cmd.Categoria, cmd.ContatoNome, cmd.Telefone, cmd.Email, cmd.Observacoes);
        repo.Atualizar(f);
        await repo.SalvarAsync(ct);
        return FornecedorMapper.ToDto(f);
    }
}

public class AtualizarAvaliacaoFornecedorHandler(IFornecedorRepository repo)
    : IRequestHandler<AtualizarAvaliacaoFornecedorCommand>
{
    public async Task Handle(AtualizarAvaliacaoFornecedorCommand cmd, CancellationToken ct)
    {
        var f = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Fornecedor não encontrado.");
        f.AtualizarAvaliacao(cmd.Nota);
        repo.Atualizar(f);
        await repo.SalvarAsync(ct);
    }
}

public class RemoverFornecedorHandler(IFornecedorRepository repo) : IRequestHandler<RemoverFornecedorCommand>
{
    public async Task Handle(RemoverFornecedorCommand cmd, CancellationToken ct)
    {
        var f = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Fornecedor não encontrado.");
        repo.Remover(f);
        await repo.SalvarAsync(ct);
    }
}

public class ListarFornecedoresHandler(IFornecedorRepository repo)
    : IRequestHandler<ListarFornecedoresQuery, PagedResult<FornecedorDto>>
{
    public async Task<PagedResult<FornecedorDto>> Handle(ListarFornecedoresQuery q, CancellationToken ct)
    {
        IEnumerable<Fornecedor> lista = q.Categoria.HasValue
            ? await repo.ListarPorCategoriaAsync(q.Categoria.Value, ct)
            : !string.IsNullOrWhiteSpace(q.Busca)
                ? await repo.BuscarAsync(q.Busca, ct)
                : await repo.ListarAsync(ct);
        var total = lista.Count();
        var items = lista.Skip((q.Pagina - 1) * q.TamanhoPagina).Take(q.TamanhoPagina).Select(FornecedorMapper.ToDto);
        return new PagedResult<FornecedorDto> { Items = items, Total = total, Pagina = q.Pagina, TamanhoPagina = q.TamanhoPagina };
    }
}

public class ObterFornecedorPorIdHandler(IFornecedorRepository repo) : IRequestHandler<ObterFornecedorPorIdQuery, FornecedorDto?>
{
    public async Task<FornecedorDto?> Handle(ObterFornecedorPorIdQuery q, CancellationToken ct)
    {
        var f = await repo.ObterPorIdAsync(q.Id, ct);
        return f is null ? null : FornecedorMapper.ToDto(f);
    }
}

// ── Validators ────────────────────────────────────────────────────────────────
public class CriarFornecedorCommandValidator : AbstractValidator<CriarFornecedorCommand>
{
    public CriarFornecedorCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ContatoNome).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Telefone).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
    }
}
