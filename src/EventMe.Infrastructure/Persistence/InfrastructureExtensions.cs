using EventMe.Application.Common;
using EventMe.Domain.Interfaces;
using EventMe.Infrastructure.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventMe.Infrastructure.Persistence;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddMySqlPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<EventMeDbContext>(opt =>
            opt.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

        services.AddScoped<IUsuarioRepository, UsuarioEfRepository>();
        services.AddScoped<IClienteRepository, ClienteEfRepository>();
        services.AddScoped<IEventoRepository, EventoEfRepository>();
        services.AddScoped<IFornecedorRepository, FornecedorEfRepository>();
        services.AddScoped<IEventoFornecedorRepository, EventoFornecedorEfRepository>();
        services.AddScoped<ITarefaRepository, TarefaEfRepository>();
        services.AddScoped<IEmailService, SmtpEmailService>();

        return services;
    }
}
