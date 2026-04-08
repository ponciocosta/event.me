using System.Text.Json;
using EventMe.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMe.Infrastructure.Persistence;

public class EventMeDbContext(DbContextOptions<EventMeDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
    public DbSet<EventoFornecedor> EventoFornecedores => Set<EventoFornecedor>();
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");
            e.Property(u => u.Nome).HasMaxLength(200).IsRequired();
            e.Property(u => u.Email).HasMaxLength(200).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.SenhaHash).HasMaxLength(500).IsRequired();
            e.Property(u => u.Perfil).HasConversion<string>().HasMaxLength(50);
            e.Property(u => u.TrocarSenha).HasDefaultValue(false);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("clientes");
            e.Property(c => c.NomeContratante).HasMaxLength(200).IsRequired();
            e.Property(c => c.NomeConjuge).HasMaxLength(200).IsRequired();
            e.Property(c => c.Email).HasMaxLength(200).IsRequired();
            e.Property(c => c.Telefone).HasMaxLength(50);
            e.Ignore(c => c.NomeCompleto);
        });

        modelBuilder.Entity<Evento>(e =>
        {
            e.ToTable("eventos");
            e.Property(ev => ev.Nome).HasMaxLength(300).IsRequired();
            e.Property(ev => ev.Tipo).HasConversion<string>().HasMaxLength(50);
            e.Property(ev => ev.Status).HasConversion<string>().HasMaxLength(50);
            e.Property(ev => ev.LocalNome).HasMaxLength(300);
            e.Property(ev => ev.LocalEndereco).HasMaxLength(500);
            e.Property(ev => ev.UsuariosAssociados)
                .HasColumnType("json")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions?)null) ?? new List<Guid>()
                );
            e.Ignore(ev => ev.TarefasConcluidas);
            e.Ignore(ev => ev.TotalTarefas);
            e.Ignore(ev => ev.ProgressoChecklist);
        });

        modelBuilder.Entity<Fornecedor>(e =>
        {
            e.ToTable("fornecedores");
            e.Property(f => f.Nome).HasMaxLength(200).IsRequired();
            e.Property(f => f.Categoria).HasConversion<string>().HasMaxLength(50);
            e.Property(f => f.ContatoNome).HasMaxLength(200);
            e.Property(f => f.Telefone).HasMaxLength(50);
            e.Property(f => f.Email).HasMaxLength(200);
            e.Property(f => f.Avaliacao).HasPrecision(3, 1);
        });

        modelBuilder.Entity<EventoFornecedor>(e =>
        {
            e.ToTable("evento_fornecedores");
            e.Property(ef => ef.StatusPagamento).HasConversion<string>().HasMaxLength(50);
            e.Property(ef => ef.ValorContratado).HasPrecision(15, 2);
        });

        modelBuilder.Entity<Tarefa>(e =>
        {
            e.ToTable("tarefas");
            e.Property(t => t.Titulo).HasMaxLength(300).IsRequired();
            e.Property(t => t.Fase).HasConversion<string>().HasMaxLength(50);
            e.Property(t => t.Prioridade).HasConversion<string>().HasMaxLength(50);
            e.Ignore(t => t.Atrasada);
        });
    }
}
