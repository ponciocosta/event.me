using EventMe.Domain.Enums;
using MediatR;

namespace EventMe.Domain.Events;

public interface IDomainEvent : INotification { }

public record EventoCriadoEvent(Guid EventoId, TipoEvento TipoEvento) : IDomainEvent;
