using EventMe.Application.Common;
using EventMe.Application.DomainEventHandlers;
using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using EventMe.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ── CQRS + Validação ──────────────────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(EventoCriadoHandler).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(EventoCriadoHandler).Assembly);

// ── Persistência MySQL ────────────────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionString 'Default' não configurada.");
builder.Services.AddMySqlPersistence(connectionString);

// ── Autenticação Cookie ───────────────────────────────────────────────────────
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opt =>
    {
        opt.Cookie.HttpOnly = true;
        opt.Cookie.SameSite = SameSiteMode.Lax;
        opt.Cookie.Name = "eventme.auth";
        opt.ExpireTimeSpan = TimeSpan.FromHours(8);
        opt.SlidingExpiration = true;
        opt.Events.OnRedirectToLogin = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        opt.Events.OnRedirectToAccessDenied = ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("ApenasAdmin", p => p.RequireRole("Administrador"));
});

// ── Controllers + JSON ────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(opt => opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// ── Swagger ───────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:4200"];
        p.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader().AllowCredentials();
    });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

// ── Global Exception Handler ──────────────────────────────────────────────────
app.Use(async (ctx, next) =>
{
    try { await next(ctx); }
    catch (EventMe.Application.Common.NotFoundException ex)
    {
        ctx.Response.StatusCode = 404;
        await ctx.Response.WriteAsJsonAsync(new { mensagem = ex.Message });
    }
    catch (EventMe.Application.Common.ConflictException ex)
    {
        ctx.Response.StatusCode = 409;
        await ctx.Response.WriteAsJsonAsync(new { mensagem = ex.Message });
    }
    catch (EventMe.Application.Common.ValidationException ex)
    {
        ctx.Response.StatusCode = 422;
        await ctx.Response.WriteAsJsonAsync(new { mensagem = "Erros de validação.", erros = ex.Erros });
    }
});

// ── Seed ──────────────────────────────────────────────────────────────────────
await SeedAsync(app);

// ── Middleware Pipeline ───────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/swagger/v1/swagger.json", "Event.me API v1");
        opt.RoutePrefix = "swagger";
    });
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// ── Seed Admin ────────────────────────────────────────────────────────────────
static async Task SeedAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EventMeDbContext>();
    await db.Database.EnsureCreatedAsync();

    var repo = scope.ServiceProvider.GetRequiredService<IUsuarioRepository>();
    if (!(await repo.ListarAsync()).Any())
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("EventMe@2026", workFactor: 12);
        var admin = Usuario.Criar("Admin Event.me", "admin@eventme.com.br", hash, PerfilUsuario.Administrador);
        await repo.AdicionarAsync(admin);
        await repo.SalvarAsync();
        app.Logger.LogInformation("Admin padrão criado: admin@eventme.com.br");
    }
}

public partial class Program { }
