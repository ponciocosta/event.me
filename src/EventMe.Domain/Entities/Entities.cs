using EventMe.Domain.Enums;

namespace EventMe.Domain.Entities;

public class Fornecedor : BaseEntity
{
    public string Nome { get; private set; } = string.Empty;
    public CategoriaFornecedor Categoria { get; private set; }
    public string ContatoNome { get; private set; } = string.Empty;
    public string Telefone { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public decimal Avaliacao { get; private set; }
    public string? Observacoes { get; private set; }

    private Fornecedor() { }

    public static Fornecedor Criar(string nome, CategoriaFornecedor categoria,
        string contatoNome, string telefone, string email, string? observacoes = null) =>
        new()
        {
            Nome = nome, Categoria = categoria, ContatoNome = contatoNome,
            Telefone = telefone, Email = email.ToLowerInvariant(),
            Avaliacao = 0, Observacoes = observacoes
        };

    public void Atualizar(string nome, CategoriaFornecedor categoria,
        string contatoNome, string telefone, string email, string? observacoes)
    {
        Nome = nome; Categoria = categoria; ContatoNome = contatoNome;
        Telefone = telefone; Email = email.ToLowerInvariant();
        Observacoes = observacoes; MarcarAtualizado();
    }

    public void AtualizarAvaliacao(decimal nota)
    {
        if (nota < 0 || nota > 5) throw new ArgumentOutOfRangeException(nameof(nota));
        Avaliacao = nota; MarcarAtualizado();
    }
}

public class EventoFornecedor : BaseEntity
{
    public Guid EventoId { get; private set; }
    public Guid FornecedorId { get; private set; }
    public decimal ValorContratado { get; private set; }
    public StatusPagamento StatusPagamento { get; private set; } = StatusPagamento.Pendente;
    public DateOnly? DataContrato { get; private set; }
    public string? Observacoes { get; private set; }

    private EventoFornecedor() { }

    public static EventoFornecedor Criar(Guid eventoId, Guid fornecedorId,
        decimal valorContratado, DateOnly? dataContrato = null, string? observacoes = null) =>
        new()
        {
            EventoId = eventoId, FornecedorId = fornecedorId,
            ValorContratado = valorContratado, DataContrato = dataContrato,
            Observacoes = observacoes, StatusPagamento = StatusPagamento.Pendente
        };

    public void MarcarPago() { StatusPagamento = StatusPagamento.Pago; MarcarAtualizado(); }
}

public class Tarefa : BaseEntity
{
    public string Titulo { get; private set; } = string.Empty;
    public FaseTarefa Fase { get; private set; }
    public PrioridadeTarefa Prioridade { get; private set; }
    public bool Concluida { get; private set; }
    public DateOnly? Prazo { get; private set; }
    public Guid EventoId { get; private set; }

    public bool Atrasada => Prazo.HasValue && Prazo.Value < DateOnly.FromDateTime(DateTime.Today) && !Concluida;

    private Tarefa() { }

    public static Tarefa Criar(string titulo, FaseTarefa fase, PrioridadeTarefa prioridade,
        Guid eventoId, DateOnly? prazo = null) =>
        new() { Titulo = titulo, Fase = fase, Prioridade = prioridade, EventoId = eventoId, Prazo = prazo };

    public void Atualizar(string titulo, PrioridadeTarefa prioridade, DateOnly? prazo)
    {
        Titulo = titulo; Prioridade = prioridade; Prazo = prazo; MarcarAtualizado();
    }

    public void Concluir() { Concluida = true; MarcarAtualizado(); }
    public void Reabrir() { Concluida = false; MarcarAtualizado(); }
}
