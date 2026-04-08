using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventMe.Infrastructure.Persistence;

// ── Base ──────────────────────────────────────────────────────────────────────
public abstract class EfRepository<T>(EventMeDbContext db) : IRepository<T> where T : BaseEntity
{
    protected readonly EventMeDbContext Db = db;
    protected DbSet<T> DbSet => Db.Set<T>();

    public async Task<T?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        => await DbSet.FindAsync([id], ct);
    public async Task<IEnumerable<T>> ListarAsync(CancellationToken ct = default)
        => await DbSet.ToListAsync(ct);
    public async Task AdicionarAsync(T entidade, CancellationToken ct = default)
        => await DbSet.AddAsync(entidade, ct);
    public void Atualizar(T entidade) => DbSet.Update(entidade);
    public void Remover(T entidade) => DbSet.Remove(entidade);
    public virtual async Task<int> SalvarAsync(CancellationToken ct = default)
        => await Db.SaveChangesAsync(ct);
}

// ── Usuario ───────────────────────────────────────────────────────────────────
public class UsuarioEfRepository(EventMeDbContext db) : EfRepository<Usuario>(db), IUsuarioRepository
{
    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant(), ct);
    public async Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
        => await DbSet.AnyAsync(u => u.Email == email.ToLowerInvariant(), ct);
}

// ── Cliente ───────────────────────────────────────────────────────────────────
public class ClienteEfRepository(EventMeDbContext db) : EfRepository<Cliente>(db), IClienteRepository
{
    public async Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
        => await DbSet.AnyAsync(c => c.Email == email.ToLowerInvariant(), ct);

    public async Task<Cliente?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(c => c.UsuarioResponsavelId == usuarioId, ct);
}

// ── Evento (despacha domain events) ──────────────────────────────────────────
public class EventoEfRepository(EventMeDbContext db, IMediator mediator)
    : EfRepository<Evento>(db), IEventoRepository
{
    public override async Task<int> SalvarAsync(CancellationToken ct = default)
    {
        var eventos = Db.ChangeTracker.Entries<Evento>().Select(e => e.Entity).ToList();
        var domainEvents = eventos.SelectMany(e => e.DomainEvents).ToList();
        eventos.ForEach(e => e.LimparDomainEvents());

        var result = await Db.SaveChangesAsync(ct);

        foreach (var de in domainEvents)
            await mediator.Publish(de, ct);

        return result;
    }

    public async Task<IEnumerable<Evento>> ListarPorClienteAsync(Guid clienteId, CancellationToken ct = default)
        => await DbSet.Where(e => e.ClienteId == clienteId).ToListAsync(ct);

    public async Task<IEnumerable<Evento>> ListarProximosAsync(int dias, CancellationToken ct = default)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var limite = hoje.AddDays(dias);
        return await DbSet.Where(e => e.DataEvento >= hoje && e.DataEvento <= limite)
            .OrderBy(e => e.DataEvento).ToListAsync(ct);
    }

    public async Task<IEnumerable<Evento>> ListarPorStatusAsync(StatusEvento status, CancellationToken ct = default)
        => await DbSet.Where(e => e.Status == status).ToListAsync(ct);

    public async Task<IEnumerable<Evento>> ListarPorUsuarioAssociadoAsync(Guid usuarioId, CancellationToken ct = default)
    {
        var todos = await DbSet.ToListAsync(ct);
        return todos.Where(e => e.UsuariosAssociados.Contains(usuarioId));
    }
}

// ── Fornecedor ────────────────────────────────────────────────────────────────
public class FornecedorEfRepository(EventMeDbContext db) : EfRepository<Fornecedor>(db), IFornecedorRepository
{
    public async Task<IEnumerable<Fornecedor>> ListarPorCategoriaAsync(CategoriaFornecedor categoria, CancellationToken ct = default)
        => await DbSet.Where(f => f.Categoria == categoria).ToListAsync(ct);

    public async Task<IEnumerable<Fornecedor>> BuscarAsync(string termo, CancellationToken ct = default)
    {
        var t = termo.ToLowerInvariant();
        return await DbSet.Where(f => f.Nome.ToLower().Contains(t) ||
            f.ContatoNome.ToLower().Contains(t) || f.Email.Contains(t)).ToListAsync(ct);
    }

    public async Task<bool> EmailExisteAsync(string email, CancellationToken ct = default)
        => await DbSet.AnyAsync(f => f.Email == email.ToLowerInvariant(), ct);
}

// ── EventoFornecedor ──────────────────────────────────────────────────────────
public class EventoFornecedorEfRepository(EventMeDbContext db)
    : EfRepository<EventoFornecedor>(db), IEventoFornecedorRepository
{
    public async Task<IEnumerable<EventoFornecedor>> ListarPorEventoAsync(Guid eventoId, CancellationToken ct = default)
        => await DbSet.Where(ef => ef.EventoId == eventoId).ToListAsync(ct);

    public async Task<EventoFornecedor?> ObterAsync(Guid eventoId, Guid fornecedorId, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(ef => ef.EventoId == eventoId && ef.FornecedorId == fornecedorId, ct);
}

// ── Tarefa ────────────────────────────────────────────────────────────────────
public class TarefaEfRepository(EventMeDbContext db) : EfRepository<Tarefa>(db), ITarefaRepository
{
    public async Task<IEnumerable<Tarefa>> ListarPorEventoAsync(Guid eventoId, CancellationToken ct = default)
        => await DbSet.Where(t => t.EventoId == eventoId)
            .OrderBy(t => t.Fase).ThenByDescending(t => t.Prioridade).ThenBy(t => t.Prazo)
            .ToListAsync(ct);

    public async Task<IEnumerable<Tarefa>> ListarAtrasadasAsync(CancellationToken ct = default)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        return await DbSet.Where(t => t.Prazo.HasValue && t.Prazo < hoje && !t.Concluida).ToListAsync(ct);
    }
}
