using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Events;
using FluentAssertions;

namespace EventMe.UnitTests.Domain;

public class EventoTests
{
    private static Evento CriarEvento(
        string nome = "Casamento Silva",
        TipoEvento tipo = TipoEvento.Casamento,
        Guid? clienteId = null) =>
        Evento.Criar(
            nome, tipo,
            new DateOnly(2026, 12, 20),
            new TimeOnly(18, 0),
            "Salão das Flores", "Rua das Flores, 100",
            200, clienteId ?? Guid.NewGuid());

    // ── Criar ────────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_DeveIniciarComStatusPlanejamento()
    {
        var evento = CriarEvento();

        evento.Status.Should().Be(StatusEvento.Planejamento);
    }

    [Fact]
    public void Criar_DeveGerarIdUnico()
    {
        var e1 = CriarEvento();
        var e2 = CriarEvento();

        e1.Id.Should().NotBe(e2.Id);
    }

    [Fact]
    public void Criar_DeveAdicionarDomainEventEventoCriado()
    {
        var evento = CriarEvento();

        evento.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<EventoCriadoEvent>();
    }

    [Fact]
    public void Criar_DomainEventDeveReferenciarMesmoEventoId()
    {
        var evento = CriarEvento();

        var domainEvent = evento.DomainEvents.OfType<EventoCriadoEvent>().Single();
        domainEvent.EventoId.Should().Be(evento.Id);
    }

    [Fact]
    public void Criar_DeveSalvarPropriedadesCorretamente()
    {
        var clienteId = Guid.NewGuid();
        var evento = Evento.Criar("Festa 2026", TipoEvento.Debutante,
            new DateOnly(2026, 5, 1), new TimeOnly(20, 0),
            "Clube ABC", "Av. Brasil, 50", 150, clienteId, "Obs de teste");

        evento.Nome.Should().Be("Festa 2026");
        evento.Tipo.Should().Be(TipoEvento.Debutante);
        evento.LocalNome.Should().Be("Clube ABC");
        evento.TotalConvidados.Should().Be(150);
        evento.ClienteId.Should().Be(clienteId);
        evento.Observacoes.Should().Be("Obs de teste");
        evento.UsuariosAssociados.Should().BeEmpty();
    }

    // ── AtualizarStatus ──────────────────────────────────────────────────────

    [Theory]
    [InlineData(StatusEvento.Confirmado)]
    [InlineData(StatusEvento.Realizado)]
    [InlineData(StatusEvento.Cancelado)]
    public void AtualizarStatus_DeveAlterarStatusCorreamente(StatusEvento novoStatus)
    {
        var evento = CriarEvento();

        evento.AtualizarStatus(novoStatus);

        evento.Status.Should().Be(novoStatus);
    }

    [Fact]
    public void AtualizarStatus_DeveMarcarAtualizadoEm()
    {
        var evento = CriarEvento();
        var antes = DateTime.UtcNow;

        evento.AtualizarStatus(StatusEvento.Confirmado);

        evento.AtualizadoEm.Should().NotBeNull();
        evento.AtualizadoEm.Should().BeOnOrAfter(antes);
    }

    // ── ProgressoChecklist ───────────────────────────────────────────────────

    [Fact]
    public void ProgressoChecklist_SemTarefasDeveRetornarZero()
    {
        var evento = CriarEvento();
        evento.TotalTarefas = 0;
        evento.TarefasConcluidas = 0;

        evento.ProgressoChecklist.Should().Be(0);
    }

    [Fact]
    public void ProgressoChecklist_MetadeConcluida_DeveRetornar50()
    {
        var evento = CriarEvento();
        evento.TotalTarefas = 10;
        evento.TarefasConcluidas = 5;

        evento.ProgressoChecklist.Should().Be(50);
    }

    [Fact]
    public void ProgressoChecklist_TodasConcluidas_DeveRetornar100()
    {
        var evento = CriarEvento();
        evento.TotalTarefas = 13;
        evento.TarefasConcluidas = 13;

        evento.ProgressoChecklist.Should().Be(100);
    }

    // ── AssociarUsuario ──────────────────────────────────────────────────────

    [Fact]
    public void AssociarUsuario_DeveAdicionarUsuarioNaLista()
    {
        var evento = CriarEvento();
        var uid = Guid.NewGuid();

        evento.AssociarUsuario(uid);

        evento.UsuariosAssociados.Should().Contain(uid);
    }

    [Fact]
    public void AssociarUsuario_MesmoUsuarioDuasVezes_NaoDuplicar()
    {
        var evento = CriarEvento();
        var uid = Guid.NewGuid();

        evento.AssociarUsuario(uid);
        evento.AssociarUsuario(uid);

        evento.UsuariosAssociados.Should().HaveCount(1);
    }

    // ── DesassociarUsuario ───────────────────────────────────────────────────

    [Fact]
    public void DesassociarUsuario_DeveRemoverUsuarioDaLista()
    {
        var evento = CriarEvento();
        var uid = Guid.NewGuid();
        evento.AssociarUsuario(uid);

        evento.DesassociarUsuario(uid);

        evento.UsuariosAssociados.Should().NotContain(uid);
    }

    [Fact]
    public void DesassociarUsuario_IdInexistente_NaoLancarExcecao()
    {
        var evento = CriarEvento();

        var act = () => evento.DesassociarUsuario(Guid.NewGuid());

        act.Should().NotThrow();
    }
}
