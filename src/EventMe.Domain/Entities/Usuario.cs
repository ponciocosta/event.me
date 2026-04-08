using EventMe.Domain.Enums;

namespace EventMe.Domain.Entities;

public class Usuario : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public PerfilUsuario Perfil { get; private set; }
    public bool Ativo { get; private set; } = true;
    public bool TrocarSenha { get; private set; }

    private Usuario() { }

    public static Usuario Criar(string nome, string email, string senhaHash, PerfilUsuario perfil) =>
        new() { Nome = nome, Email = email.ToLowerInvariant(), SenhaHash = senhaHash, Perfil = perfil, Ativo = true };

    public void Atualizar(string nome, string email, PerfilUsuario perfil)
    {
        Nome = nome; Email = email.ToLowerInvariant(); Perfil = perfil; MarcarAtualizado();
    }

    /// <summary>Troca voluntária — limpa o flag de troca obrigatória.</summary>
    public void AlterarSenha(string novoHash) { SenhaHash = novoHash; TrocarSenha = false; MarcarAtualizado(); }

    /// <summary>Define senha provisória e exige troca no próximo login.</summary>
    public void DefinirSenhaProvisoria(string novoHash) { SenhaHash = novoHash; TrocarSenha = true; MarcarAtualizado(); }

    public void Desativar() { Ativo = false; MarcarAtualizado(); }
    public void Ativar() { Ativo = true; MarcarAtualizado(); }
}
