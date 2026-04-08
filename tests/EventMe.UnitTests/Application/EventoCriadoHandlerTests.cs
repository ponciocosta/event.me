using EventMe.Application.DomainEventHandlers;
using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Events;
using EventMe.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace EventMe.UnitTests.Application;

public class EventoCriadoHandlerTests
{
    private readonly ITarefaRepository _repo = Substitute.For<ITarefaRepository>();
    private readonly EventoCriadoHandler _handler;

    public EventoCriadoHandlerTests()
    {
        _handler = new EventoCriadoHandler(_repo);
    }

    [Fact]
    public async Task Handle_DeveCriar13TarefasPadrao()
    {
        var eventoId = Guid.NewGuid();
        var notification = new EventoCriadoEvent(eventoId, TipoEvento.Casamento);
        var tarefasAdicionadas = new List<Tarefa>();

        await _repo.AdicionarAsync(Arg.Do<Tarefa>(t => tarefasAdicionadas.Add(t)), Arg.Any<CancellationToken>());

        await _handler.Handle(notification, CancellationToken.None);

        tarefasAdicionadas.Should().HaveCount(13);
    }

    [Fact]
    public async Task Handle_TodasAsTarefasDevemRefernciarOEventoCorreto()
    {
        var eventoId = Guid.NewGuid();
        var notification = new EventoCriadoEvent(eventoId, TipoEvento.Casamento);
        var tarefasAdicionadas = new List<Tarefa>();

        await _repo.AdicionarAsync(Arg.Do<Tarefa>(t => tarefasAdicionadas.Add(t)), Arg.Any<CancellationToken>());

        await _handler.Handle(notification, CancellationToken.None);

        tarefasAdicionadas.Should().AllSatisfy(t => t.EventoId.Should().Be(eventoId));
    }

    [Fact]
    public async Task Handle_DeveConterTarefasDeTodasAsFases()
    {
        var notification = new EventoCriadoEvent(Guid.NewGuid(), TipoEvento.Casamento);
        var tarefasAdicionadas = new List<Tarefa>();

        await _repo.AdicionarAsync(Arg.Do<Tarefa>(t => tarefasAdicionadas.Add(t)), Arg.Any<CancellationToken>());

        await _handler.Handle(notification, CancellationToken.None);

        tarefasAdicionadas.Select(t => t.Fase).Distinct()
            .Should().BeEquivalentTo([FaseTarefa.PreEvento, FaseTarefa.DiaDoEvento, FaseTarefa.PosEvento]);
    }

    [Fact]
    public async Task Handle_DeveChamarSalvarAsyncUmaVez()
    {
        var notification = new EventoCriadoEvent(Guid.NewGuid(), TipoEvento.Casamento);

        await _handler.Handle(notification, CancellationToken.None);

        await _repo.Received(1).SalvarAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_TodasAsTarefasDevemIniciarNaoConcluidas()
    {
        var notification = new EventoCriadoEvent(Guid.NewGuid(), TipoEvento.Casamento);
        var tarefasAdicionadas = new List<Tarefa>();

        await _repo.AdicionarAsync(Arg.Do<Tarefa>(t => tarefasAdicionadas.Add(t)), Arg.Any<CancellationToken>());

        await _handler.Handle(notification, CancellationToken.None);

        tarefasAdicionadas.Should().AllSatisfy(t => t.Concluida.Should().BeFalse());
    }
}
