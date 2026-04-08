using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using FluentAssertions;

namespace EventMe.UnitTests.Domain;

public class TarefaTests
{
    private static Tarefa CriarTarefa(
        string titulo = "Contratar fotógrafo",
        FaseTarefa fase = FaseTarefa.PreEvento,
        PrioridadeTarefa prioridade = PrioridadeTarefa.Alta,
        DateOnly? prazo = null) =>
        Tarefa.Criar(titulo, fase, prioridade, Guid.NewGuid(), prazo);

    // ── Criar ────────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_DeveIniciarNaoConcluida()
    {
        var tarefa = CriarTarefa();

        tarefa.Concluida.Should().BeFalse();
    }

    [Fact]
    public void Criar_DeveSalvarPropriedadesCorretamente()
    {
        var eventoId = Guid.NewGuid();
        var prazo = new DateOnly(2026, 11, 1);
        var tarefa = Tarefa.Criar("Enviar convites", FaseTarefa.PreEvento,
            PrioridadeTarefa.Media, eventoId, prazo);

        tarefa.Titulo.Should().Be("Enviar convites");
        tarefa.Fase.Should().Be(FaseTarefa.PreEvento);
        tarefa.Prioridade.Should().Be(PrioridadeTarefa.Media);
        tarefa.EventoId.Should().Be(eventoId);
        tarefa.Prazo.Should().Be(prazo);
    }

    // ── Concluir / Reabrir ───────────────────────────────────────────────────

    [Fact]
    public void Concluir_DeveMarcarConcluida()
    {
        var tarefa = CriarTarefa();

        tarefa.Concluir();

        tarefa.Concluida.Should().BeTrue();
    }

    [Fact]
    public void Reabrir_DeveDesmarcarConcluida()
    {
        var tarefa = CriarTarefa();
        tarefa.Concluir();

        tarefa.Reabrir();

        tarefa.Concluida.Should().BeFalse();
    }

    [Fact]
    public void Concluir_DeveMarcarAtualizadoEm()
    {
        var tarefa = CriarTarefa();
        var antes = DateTime.UtcNow;

        tarefa.Concluir();

        tarefa.AtualizadoEm.Should().NotBeNull();
        tarefa.AtualizadoEm.Should().BeOnOrAfter(antes);
    }

    // ── Atrasada ─────────────────────────────────────────────────────────────

    [Fact]
    public void Atrasada_SemPrazo_DeveSerFalso()
    {
        var tarefa = CriarTarefa(prazo: null);

        tarefa.Atrasada.Should().BeFalse();
    }

    [Fact]
    public void Atrasada_PrazoNoPassadoNaoConcluida_DeveSerVerdadeiro()
    {
        var prazoPassado = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
        var tarefa = CriarTarefa(prazo: prazoPassado);

        tarefa.Atrasada.Should().BeTrue();
    }

    [Fact]
    public void Atrasada_PrazoNoPassadoConcluida_DeveSerFalso()
    {
        var prazoPassado = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
        var tarefa = CriarTarefa(prazo: prazoPassado);
        tarefa.Concluir();

        tarefa.Atrasada.Should().BeFalse();
    }

    [Fact]
    public void Atrasada_PrazoNoFuturo_DeveSerFalso()
    {
        var prazoFuturo = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
        var tarefa = CriarTarefa(prazo: prazoFuturo);

        tarefa.Atrasada.Should().BeFalse();
    }

    // ── Atualizar ────────────────────────────────────────────────────────────

    [Fact]
    public void Atualizar_DeveAlterarTituloEPrioridade()
    {
        var tarefa = CriarTarefa();
        var novoPrazo = new DateOnly(2027, 3, 1);

        tarefa.Atualizar("Novo título", PrioridadeTarefa.Urgente, novoPrazo);

        tarefa.Titulo.Should().Be("Novo título");
        tarefa.Prioridade.Should().Be(PrioridadeTarefa.Urgente);
        tarefa.Prazo.Should().Be(novoPrazo);
    }
}
