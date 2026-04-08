using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Events;
using EventMe.Domain.Interfaces;
using MediatR;

namespace EventMe.Application.DomainEventHandlers;

public class EventoCriadoHandler(ITarefaRepository repo) : INotificationHandler<EventoCriadoEvent>
{
    private static readonly (string Titulo, FaseTarefa Fase, PrioridadeTarefa Prioridade)[] TarefasPadrao =
    [
        ("Definir tema e paleta de cores", FaseTarefa.PreEvento, PrioridadeTarefa.Alta),
        ("Contratar fotógrafo", FaseTarefa.PreEvento, PrioridadeTarefa.Urgente),
        ("Contratar videomaker", FaseTarefa.PreEvento, PrioridadeTarefa.Alta),
        ("Contratar buffet / catering", FaseTarefa.PreEvento, PrioridadeTarefa.Urgente),
        ("Contratar decoração", FaseTarefa.PreEvento, PrioridadeTarefa.Alta),
        ("Definir e contratar música / DJ / banda", FaseTarefa.PreEvento, PrioridadeTarefa.Alta),
        ("Enviar convites", FaseTarefa.PreEvento, PrioridadeTarefa.Media),
        ("Confirmar lista de convidados", FaseTarefa.PreEvento, PrioridadeTarefa.Media),
        ("Confirmar chegada de todos os fornecedores", FaseTarefa.DiaDoEvento, PrioridadeTarefa.Urgente),
        ("Checar setup decoração e som", FaseTarefa.DiaDoEvento, PrioridadeTarefa.Urgente),
        ("Coordenar cerimônia e recepção", FaseTarefa.DiaDoEvento, PrioridadeTarefa.Urgente),
        ("Enviar agradecimentos / recados", FaseTarefa.PosEvento, PrioridadeTarefa.Baixa),
        ("Recolher materiais e fazer balanço", FaseTarefa.PosEvento, PrioridadeTarefa.Baixa),
    ];

    public async Task Handle(EventoCriadoEvent notification, CancellationToken ct)
    {
        foreach (var (titulo, fase, prioridade) in TarefasPadrao)
        {
            var tarefa = Tarefa.Criar(titulo, fase, prioridade, notification.EventoId);
            await repo.AdicionarAsync(tarefa, ct);
        }
        await repo.SalvarAsync(ct);
    }
}
