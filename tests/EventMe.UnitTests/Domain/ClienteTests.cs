using EventMe.Domain.Entities;
using FluentAssertions;

namespace EventMe.UnitTests.Domain;

public class ClienteTests
{
    private static Cliente CriarCliente(
        string nomeContratante = "Maria Silva",
        string nomeConjuge = "João Silva",
        string email = "maria@example.com",
        string telefone = "11999990000",
        Guid? usuarioId = null) =>
        Cliente.Criar(nomeContratante, nomeConjuge, email, telefone,
            usuarioId ?? Guid.NewGuid());

    // ── Criar ────────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_DeveGerarIdUnico()
    {
        var c1 = CriarCliente();
        var c2 = CriarCliente();

        c1.Id.Should().NotBe(c2.Id);
    }

    [Fact]
    public void Criar_DeveNormalizarEmailParaMinusculo()
    {
        var cliente = CriarCliente(email: "Maria@Example.COM");

        cliente.Email.Should().Be("maria@example.com");
    }

    [Fact]
    public void Criar_NomeCompletoDeveCombinarContratanteEConjuge()
    {
        var cliente = CriarCliente("Maria Silva", "João Silva");

        cliente.NomeCompleto.Should().Be("Maria Silva & João Silva");
    }

    [Fact]
    public void Criar_DeveSalvarPropriedadesCorretamente()
    {
        var uid = Guid.NewGuid();
        var cliente = CriarCliente("Ana", "Pedro", "ana@ex.com", "11000001111", uid);

        cliente.NomeContratante.Should().Be("Ana");
        cliente.NomeConjuge.Should().Be("Pedro");
        cliente.Telefone.Should().Be("11000001111");
        cliente.UsuarioResponsavelId.Should().Be(uid);
        cliente.DataCasamento.Should().BeNull();
    }

    // ── DefinirDataCasamento ─────────────────────────────────────────────────

    [Fact]
    public void DefinirDataCasamento_DeveAtualizarData()
    {
        var cliente = CriarCliente();
        var data = new DateOnly(2026, 12, 20);

        cliente.DefinirDataCasamento(data);

        cliente.DataCasamento.Should().Be(data);
    }

    [Fact]
    public void DefinirDataCasamento_DeveMarcarAtualizadoEm()
    {
        var cliente = CriarCliente();
        var antes = DateTime.UtcNow;

        cliente.DefinirDataCasamento(new DateOnly(2027, 6, 15));

        cliente.AtualizadoEm.Should().NotBeNull();
        cliente.AtualizadoEm.Should().BeOnOrAfter(antes);
    }

    // ── VincularUsuario ──────────────────────────────────────────────────────

    [Fact]
    public void VincularUsuario_DeveAtualizarUsuarioResponsavel()
    {
        var cliente = CriarCliente();
        var novoUid = Guid.NewGuid();

        cliente.VincularUsuario(novoUid);

        cliente.UsuarioResponsavelId.Should().Be(novoUid);
    }

    // ── Atualizar ────────────────────────────────────────────────────────────

    [Fact]
    public void Atualizar_DeveAlterarCamposEDeixarDataIntacta()
    {
        var cliente = CriarCliente();
        var data = new DateOnly(2026, 8, 10);
        cliente.DefinirDataCasamento(data);

        cliente.Atualizar("Laura", "Pedro", "laura@ex.com", "999");

        cliente.NomeContratante.Should().Be("Laura");
        cliente.NomeConjuge.Should().Be("Pedro");
        cliente.Email.Should().Be("laura@ex.com");
        cliente.Telefone.Should().Be("999");
        cliente.DataCasamento.Should().Be(data); // não alterada
    }
}
