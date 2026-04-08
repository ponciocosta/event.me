using EventMe.Domain.Enums;
using EventMe.Domain.Events;

namespace EventMe.Domain.Entities;

public class Evento : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public TipoEvento Tipo { get; private set; }
    public StatusEvento Status { get; private set; } = StatusEvento.Planejamento;
    public DateOnly DataEvento { get; private set; }
    public TimeOnly HorarioInicio { get; private set; }
    public string LocalNome { get; private set; } = string.Empty;
    public string LocalEndereco { get; private set; } = string.Empty;
    public int TotalConvidados { get; private set; }
    public string? Observacoes { get; private set; }
    public Guid ClienteId { get; private set; }
    public List<Guid> UsuariosAssociados { get; private set; } = [];

    // Computados (não persistidos)
    public int TarefasConcluidas { get; set; }
    public int TotalTarefas { get; set; }
    public double ProgressoChecklist => TotalTarefas == 0 ? 0 : (double)TarefasConcluidas / TotalTarefas * 100;

    private Evento() { }

    public static Evento Criar(string nome, TipoEvento tipo, DateOnly dataEvento,
        TimeOnly horarioInicio, string localNome, string localEndereco,
        int totalConvidados, Guid clienteId, string? observacoes = null)
    {
        var evento = new Evento
        {
            Nome = nome, Tipo = tipo, DataEvento = dataEvento,
            HorarioInicio = horarioInicio, LocalNome = localNome,
            LocalEndereco = localEndereco, TotalConvidados = totalConvidados,
            ClienteId = clienteId, Observacoes = observacoes,
            Status = StatusEvento.Planejamento
        };
        evento.AdicionarEvento(new EventoCriadoEvent(evento.Id, tipo));
        return evento;
    }

    public void Atualizar(string nome, TipoEvento tipo, DateOnly dataEvento,
        TimeOnly horarioInicio, string localNome, string localEndereco,
        int totalConvidados, string? observacoes)
    {
        Nome = nome; Tipo = tipo; DataEvento = dataEvento;
        HorarioInicio = horarioInicio; LocalNome = localNome;
        LocalEndereco = localEndereco; TotalConvidados = totalConvidados;
        Observacoes = observacoes; MarcarAtualizado();
    }

    public void AtualizarStatus(StatusEvento novoStatus) { Status = novoStatus; MarcarAtualizado(); }

    public void AssociarUsuario(Guid usuarioId)
    {
        if (!UsuariosAssociados.Contains(usuarioId)) UsuariosAssociados.Add(usuarioId);
        MarcarAtualizado();
    }

    public void DesassociarUsuario(Guid usuarioId) { UsuariosAssociados.Remove(usuarioId); MarcarAtualizado(); }
}
