using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using FluentAssertions;

namespace EventMe.UnitTests.Domain;

public class FornecedorTests
{
    private static Fornecedor CriarFornecedor(
        string nome = "Foto Arte",
        CategoriaFornecedor categoria = CategoriaFornecedor.Fotografia,
        string email = "foto@example.com") =>
        Fornecedor.Criar(nome, categoria, "Carlos Foto", "11999990000", email);

    // ── Criar ────────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_DeveIniciarComAvaliacaoZero()
    {
        var fornecedor = CriarFornecedor();

        fornecedor.Avaliacao.Should().Be(0);
    }

    [Fact]
    public void Criar_DeveNormalizarEmailParaMinusculo()
    {
        var fornecedor = CriarFornecedor(email: "Foto@EXAMPLE.COM");

        fornecedor.Email.Should().Be("foto@example.com");
    }

    [Fact]
    public void Criar_DeveSalvarPropriedadesCorretamente()
    {
        var fornecedor = Fornecedor.Criar("Buffet Royal", CategoriaFornecedor.Buffet,
            "Joana", "1100000000", "buffet@royal.com", "Especializado em casamentos");

        fornecedor.Nome.Should().Be("Buffet Royal");
        fornecedor.Categoria.Should().Be(CategoriaFornecedor.Buffet);
        fornecedor.ContatoNome.Should().Be("Joana");
        fornecedor.Observacoes.Should().Be("Especializado em casamentos");
    }

    // ── AtualizarAvaliacao ───────────────────────────────────────────────────

    [Theory]
    [InlineData(0)]
    [InlineData(2.5)]
    [InlineData(5)]
    public void AtualizarAvaliacao_ValoresValidos_DeveAtualizar(decimal nota)
    {
        var fornecedor = CriarFornecedor();

        fornecedor.AtualizarAvaliacao(nota);

        fornecedor.Avaliacao.Should().Be(nota);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(5.1)]
    [InlineData(-10)]
    public void AtualizarAvaliacao_ValoresInvalidos_DeveLancarArgumentOutOfRange(decimal nota)
    {
        var fornecedor = CriarFornecedor();

        var act = () => fornecedor.AtualizarAvaliacao(nota);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AtualizarAvaliacao_DeveMarcarAtualizadoEm()
    {
        var fornecedor = CriarFornecedor();
        var antes = DateTime.UtcNow;

        fornecedor.AtualizarAvaliacao(4.5m);

        fornecedor.AtualizadoEm.Should().NotBeNull();
        fornecedor.AtualizadoEm.Should().BeOnOrAfter(antes);
    }
}

public class EventoFornecedorTests
{
    // ── Criar ────────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_DeveIniciarComStatusPendente()
    {
        var ef = EventoFornecedor.Criar(Guid.NewGuid(), Guid.NewGuid(), 5000);

        ef.StatusPagamento.Should().Be(StatusPagamento.Pendente);
    }

    [Fact]
    public void Criar_DeveSalvarValorContratado()
    {
        var ef = EventoFornecedor.Criar(Guid.NewGuid(), Guid.NewGuid(), 12500.50m);

        ef.ValorContratado.Should().Be(12500.50m);
    }

    // ── MarcarPago ───────────────────────────────────────────────────────────

    [Fact]
    public void MarcarPago_DeveAlterarStatusParaPago()
    {
        var ef = EventoFornecedor.Criar(Guid.NewGuid(), Guid.NewGuid(), 3000);

        ef.MarcarPago();

        ef.StatusPagamento.Should().Be(StatusPagamento.Pago);
    }

    [Fact]
    public void MarcarPago_DeveMarcarAtualizadoEm()
    {
        var ef = EventoFornecedor.Criar(Guid.NewGuid(), Guid.NewGuid(), 3000);
        var antes = DateTime.UtcNow;

        ef.MarcarPago();

        ef.AtualizadoEm.Should().NotBeNull();
        ef.AtualizadoEm.Should().BeOnOrAfter(antes);
    }
}
