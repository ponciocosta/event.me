using EventMe.Domain.Entities;
using EventMe.Domain.Enums;

namespace EventMe.Domain.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<T>> ListarAsync(CancellationToken ct = default);
    Task AdicionarAsync(T entidade, CancellationToken ct = default);
    void Atualizar(T entidade);
    void Remover(T entidade);
    Task<int> SalvarAsync(CancellationToken ct = default);
}

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default);
    Task<bool> EmailExisteAsync(string email, CancellationToken ct = default);
}

public interface IClienteRepository : IRepository<Cliente>
{
    Task<bool> EmailExisteAsync(string email, CancellationToken ct = default);
    Task<Cliente?> ObterPorUsuarioAsync(Guid usuarioId, CancellationToken ct = default);
}

public interface IEventoRepository : IRepository<Evento>
{
    Task<IEnumerable<Evento>> ListarPorClienteAsync(Guid clienteId, CancellationToken ct = default);
    Task<IEnumerable<Evento>> ListarProximosAsync(int dias, CancellationToken ct = default);
    Task<IEnumerable<Evento>> ListarPorStatusAsync(StatusEvento status, CancellationToken ct = default);
    Task<IEnumerable<Evento>> ListarPorUsuarioAssociadoAsync(Guid usuarioId, CancellationToken ct = default);
}

public interface IFornecedorRepository : IRepository<Fornecedor>
{
    Task<IEnumerable<Fornecedor>> ListarPorCategoriaAsync(CategoriaFornecedor categoria, CancellationToken ct = default);
    Task<IEnumerable<Fornecedor>> BuscarAsync(string termo, CancellationToken ct = default);
    Task<bool> EmailExisteAsync(string email, CancellationToken ct = default);
}

public interface IEventoFornecedorRepository : IRepository<EventoFornecedor>
{
    Task<IEnumerable<EventoFornecedor>> ListarPorEventoAsync(Guid eventoId, CancellationToken ct = default);
    Task<EventoFornecedor?> ObterAsync(Guid eventoId, Guid fornecedorId, CancellationToken ct = default);
}

public interface ITarefaRepository : IRepository<Tarefa>
{
    Task<IEnumerable<Tarefa>> ListarPorEventoAsync(Guid eventoId, CancellationToken ct = default);
    Task<IEnumerable<Tarefa>> ListarAtrasadasAsync(CancellationToken ct = default);
}
