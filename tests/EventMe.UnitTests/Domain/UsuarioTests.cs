using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using FluentAssertions;

namespace EventMe.UnitTests.Domain;

public class UsuarioTests
{
    private static Usuario CriarUsuario(
        string nome = "Ana Lima",
        string email = "ana@example.com",
        string senhaHash = "hash123",
        PerfilUsuario perfil = PerfilUsuario.Administrador) =>
        Usuario.Criar(nome, email, senhaHash, perfil);

    // ── Criar ────────────────────────────────────────────────────────────────

    [Fact]
    public void Criar_DeveGerarIdUnico()
    {
        var u1 = CriarUsuario();
        var u2 = CriarUsuario();

        u1.Id.Should().NotBe(u2.Id);
    }

    [Fact]
    public void Criar_DeveNormalizarEmailParaMinusculo()
    {
        var usuario = CriarUsuario(email: "Ana.Lima@Example.COM");

        usuario.Email.Should().Be("ana.lima@example.com");
    }

    [Fact]
    public void Criar_DeveSalvarPropriedadesCorretamente()
    {
        var usuario = CriarUsuario("Carlos Souza", "carlos@ex.com", "xhash", PerfilUsuario.Cliente);

        usuario.Nome.Should().Be("Carlos Souza");
        usuario.Email.Should().Be("carlos@ex.com");
        usuario.SenhaHash.Should().Be("xhash");
        usuario.Perfil.Should().Be(PerfilUsuario.Cliente);
        usuario.Ativo.Should().BeTrue();
        usuario.TrocarSenha.Should().BeFalse();
    }

    // ── AlterarSenha ─────────────────────────────────────────────────────────

    [Fact]
    public void AlterarSenha_DeveAtualizarHashELimparFlagTrocarSenha()
    {
        var usuario = CriarUsuario();
        usuario.DefinirSenhaProvisoria("provisorio_hash");

        usuario.AlterarSenha("novo_hash_seguro");

        usuario.SenhaHash.Should().Be("novo_hash_seguro");
        usuario.TrocarSenha.Should().BeFalse();
    }

    [Fact]
    public void AlterarSenha_DeveMarcarAtualizadoEm()
    {
        var usuario = CriarUsuario();
        var antes = DateTime.UtcNow;

        usuario.AlterarSenha("novo_hash");

        usuario.AtualizadoEm.Should().NotBeNull();
        usuario.AtualizadoEm.Should().BeOnOrAfter(antes);
    }

    // ── DefinirSenhaProvisoria ────────────────────────────────────────────────

    [Fact]
    public void DefinirSenhaProvisoria_DeveAtivarFlagTrocarSenha()
    {
        var usuario = CriarUsuario();

        usuario.DefinirSenhaProvisoria("hash_provisorio");

        usuario.TrocarSenha.Should().BeTrue();
        usuario.SenhaHash.Should().Be("hash_provisorio");
    }

    // ── Ativar / Desativar ───────────────────────────────────────────────────

    [Fact]
    public void Desativar_DeveDefinirAtivoComoFalso()
    {
        var usuario = CriarUsuario();

        usuario.Desativar();

        usuario.Ativo.Should().BeFalse();
    }

    [Fact]
    public void Ativar_DeveDefinirAtivoComoVerdadeiro()
    {
        var usuario = CriarUsuario();
        usuario.Desativar();

        usuario.Ativar();

        usuario.Ativo.Should().BeTrue();
    }

    // ── Atualizar ────────────────────────────────────────────────────────────

    [Fact]
    public void Atualizar_DeveAlterarNomeEmailEPerfil()
    {
        var usuario = CriarUsuario();

        usuario.Atualizar("Novo Nome", "Novo@EMAIL.com", PerfilUsuario.Cliente);

        usuario.Nome.Should().Be("Novo Nome");
        usuario.Email.Should().Be("novo@email.com");
        usuario.Perfil.Should().Be(PerfilUsuario.Cliente);
    }
}
