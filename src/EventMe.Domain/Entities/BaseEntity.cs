using EventMe.Domain.Events;

namespace EventMe.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CriadoEm { get; protected set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; protected set; }

    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AdicionarEvento(IDomainEvent evento) => _domainEvents.Add(evento);
    public void LimparDomainEvents() => _domainEvents.Clear();
    protected void MarcarAtualizado() => AtualizadoEm = DateTime.UtcNow;
}
