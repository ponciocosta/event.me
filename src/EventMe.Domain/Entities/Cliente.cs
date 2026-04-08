namespace EventMe.Domain.Entities;

public class Cliente : BaseEntity
{
    public string NomeContratante { get; private set; } = string.Empty;
    public string NomeConjuge { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Telefone { get; private set; } = string.Empty;
    public DateOnly? DataCasamento { get; private set; }
    public Guid UsuarioResponsavelId { get; private set; }

    public string NomeCompleto => $"{NomeContratante} & {NomeConjuge}";

    private Cliente() { }

    public static Cliente Criar(string nomeContratante, string nomeConjuge,
        string email, string telefone, Guid usuarioResponsavelId) =>
        new()
        {
            NomeContratante = nomeContratante,
            NomeConjuge = nomeConjuge,
            Email = email.ToLowerInvariant(),
            Telefone = telefone,
            UsuarioResponsavelId = usuarioResponsavelId
        };

    public void Atualizar(string nomeContratante, string nomeConjuge, string email, string telefone)
    {
        NomeContratante = nomeContratante; NomeConjuge = nomeConjuge;
        Email = email.ToLowerInvariant(); Telefone = telefone; MarcarAtualizado();
    }
    public void DefinirDataCasamento(DateOnly data) { DataCasamento = data; MarcarAtualizado(); }
    public void VincularUsuario(Guid usuarioId) { UsuarioResponsavelId = usuarioId; MarcarAtualizado(); }
}
