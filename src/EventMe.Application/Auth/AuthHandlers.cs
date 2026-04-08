using EventMe.Application.Common;
using EventMe.Domain.Entities;
using EventMe.Domain.Enums;
using EventMe.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace EventMe.Application.Auth;

// ── DTOs ──────────────────────────────────────────────────────────────────────
public record UsuarioDto(Guid Id, string Nome, string Email, string Perfil, bool Ativo, bool TrocarSenha);
public record LoginResultDto(Guid Id, string Nome, string Email, string Perfil, bool TrocarSenha);

// ── Commands / Queries ────────────────────────────────────────────────────────
public record LoginCommand(string Email, string Senha) : IRequest<LoginResultDto>;
public record CriarUsuarioCommand(string Nome, string Email, string Senha, PerfilUsuario Perfil) : IRequest<UsuarioDto>;
public record AtualizarUsuarioCommand(Guid Id, string Nome, string Email, PerfilUsuario Perfil) : IRequest<UsuarioDto>;
public record AtualizarAtivoUsuarioCommand(Guid Id, bool Ativo) : IRequest;
public record AlterarSenhaCommand(Guid UsuarioId, string SenhaAtual, string NovaSenha) : IRequest;
public record ResetSenhaAdminCommand(Guid Id, string NovaSenha) : IRequest;
public record EsqueceuSenhaCommand(string Email) : IRequest;
public record TrocarSenhaObrigatorioCommand(Guid UsuarioId, string NovaSenha) : IRequest;
public record ListarUsuariosQuery : IRequest<IEnumerable<UsuarioDto>>;
public record ObterUsuarioPorIdQuery(Guid Id) : IRequest<UsuarioDto?>;

// ── Mapper ────────────────────────────────────────────────────────────────────
static file class UsuarioMapper
{
    public static UsuarioDto ToDto(Usuario u) =>
        new(u.Id, u.Nome, u.Email, u.Perfil.ToString(), u.Ativo, u.TrocarSenha);
}

// ── Handlers ─────────────────────────────────────────────────────────────────
public class LoginHandler(IUsuarioRepository repo) : IRequestHandler<LoginCommand, LoginResultDto>
{
    public async Task<LoginResultDto> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorEmailAsync(cmd.Email.ToLowerInvariant(), ct)
            ?? throw new NotFoundException("E-mail ou senha inválidos.");
        if (!usuario.Ativo) throw new NotFoundException("Usuário inativo.");
        if (!BCrypt.Net.BCrypt.Verify(cmd.Senha, usuario.SenhaHash))
            throw new NotFoundException("E-mail ou senha inválidos.");
        return new LoginResultDto(usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil.ToString(), usuario.TrocarSenha);
    }
}

public class CriarUsuarioHandler(IUsuarioRepository repo) : IRequestHandler<CriarUsuarioCommand, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(CriarUsuarioCommand cmd, CancellationToken ct)
    {
        if (await repo.EmailExisteAsync(cmd.Email, ct))
            throw new ConflictException("E-mail já cadastrado.");
        var hash = BCrypt.Net.BCrypt.HashPassword(cmd.Senha, workFactor: 12);
        var usuario = Usuario.Criar(cmd.Nome, cmd.Email, hash, cmd.Perfil);
        await repo.AdicionarAsync(usuario, ct);
        await repo.SalvarAsync(ct);
        return UsuarioMapper.ToDto(usuario);
    }
}

public class AtualizarUsuarioHandler(IUsuarioRepository repo) : IRequestHandler<AtualizarUsuarioCommand, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(AtualizarUsuarioCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Usuário não encontrado.");
        if (!usuario.Email.Equals(cmd.Email, StringComparison.OrdinalIgnoreCase) &&
            await repo.EmailExisteAsync(cmd.Email, ct))
            throw new ConflictException("E-mail já em uso.");
        usuario.Atualizar(cmd.Nome, cmd.Email, cmd.Perfil);
        repo.Atualizar(usuario);
        await repo.SalvarAsync(ct);
        return UsuarioMapper.ToDto(usuario);
    }
}

public class AtualizarAtivoUsuarioHandler(IUsuarioRepository repo) : IRequestHandler<AtualizarAtivoUsuarioCommand>
{
    public async Task Handle(AtualizarAtivoUsuarioCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Usuário não encontrado.");
        if (cmd.Ativo) usuario.Ativar(); else usuario.Desativar();
        repo.Atualizar(usuario);
        await repo.SalvarAsync(ct);
    }
}

public class AlterarSenhaHandler(IUsuarioRepository repo) : IRequestHandler<AlterarSenhaCommand>
{
    public async Task Handle(AlterarSenhaCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorIdAsync(cmd.UsuarioId, ct) ?? throw new NotFoundException("Usuário não encontrado.");
        if (!BCrypt.Net.BCrypt.Verify(cmd.SenhaAtual, usuario.SenhaHash))
            throw new ConflictException("Senha atual incorreta.");
        usuario.AlterarSenha(BCrypt.Net.BCrypt.HashPassword(cmd.NovaSenha, workFactor: 12));
        repo.Atualizar(usuario);
        await repo.SalvarAsync(ct);
    }
}

public class ResetSenhaAdminHandler(IUsuarioRepository repo) : IRequestHandler<ResetSenhaAdminCommand>
{
    public async Task Handle(ResetSenhaAdminCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorIdAsync(cmd.Id, ct) ?? throw new NotFoundException("Usuário não encontrado.");
        usuario.DefinirSenhaProvisoria(BCrypt.Net.BCrypt.HashPassword(cmd.NovaSenha, workFactor: 12));
        repo.Atualizar(usuario);
        await repo.SalvarAsync(ct);
    }
}

public class EsqueceuSenhaHandler(IUsuarioRepository repo, IEmailService email, Microsoft.Extensions.Logging.ILogger<EsqueceuSenhaHandler> logger)
    : IRequestHandler<EsqueceuSenhaCommand>
{
    public async Task Handle(EsqueceuSenhaCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorEmailAsync(cmd.Email.ToLowerInvariant(), ct);

        // Não revela se o e-mail existe ou não
        if (usuario is null || !usuario.Ativo) return;

        var senhaProvisoria = GerarSenhaProvisoria();
        logger.LogWarning(">>> SENHA PROVISÓRIA [{Email}]: {Senha} <<<", usuario.Email, senhaProvisoria);

        usuario.DefinirSenhaProvisoria(BCrypt.Net.BCrypt.HashPassword(senhaProvisoria, workFactor: 12));
        repo.Atualizar(usuario);
        await repo.SalvarAsync(ct);

        var corpo = $"""
            <div style="font-family:sans-serif;max-width:480px;margin:0 auto">
              <h2 style="color:#C9796A">Event.me — Redefinição de senha</h2>
              <p>Olá, <strong>{usuario.Nome}</strong>!</p>
              <p>Recebemos uma solicitação de redefinição de senha para sua conta.</p>
              <p>Sua senha provisória é:</p>
              <div style="background:#f5f0ed;border-radius:8px;padding:16px 24px;text-align:center;margin:16px 0">
                <span style="font-size:22px;font-weight:700;letter-spacing:4px;color:#1E1A18">{senhaProvisoria}</span>
              </div>
              <p>Ao acessar o sistema com esta senha você será redirecionado para criar uma nova senha.</p>
              <p style="color:#8A8178;font-size:13px">Se você não solicitou essa redefinição, ignore este e-mail.</p>
            </div>
            """;

        await email.EnviarAsync(usuario.Email, "Event.me — Sua senha provisória", corpo, ct);
    }

    private static string GerarSenhaProvisoria()
    {
        const string maiusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string minusculas = "abcdefghjkmnpqrstuvwxyz";
        const string digitos = "23456789";
        const string especiais = "@#!&*";

        var chars = new char[]
        {
            maiusculas[RandomNumberGenerator.GetInt32(maiusculas.Length)],
            maiusculas[RandomNumberGenerator.GetInt32(maiusculas.Length)],
            minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)],
            minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)],
            digitos[RandomNumberGenerator.GetInt32(digitos.Length)],
            digitos[RandomNumberGenerator.GetInt32(digitos.Length)],
            especiais[RandomNumberGenerator.GetInt32(especiais.Length)],
            especiais[RandomNumberGenerator.GetInt32(especiais.Length)],
        };

        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }
}

public class TrocarSenhaObrigatorioHandler(IUsuarioRepository repo) : IRequestHandler<TrocarSenhaObrigatorioCommand>
{
    public async Task Handle(TrocarSenhaObrigatorioCommand cmd, CancellationToken ct)
    {
        var usuario = await repo.ObterPorIdAsync(cmd.UsuarioId, ct) ?? throw new NotFoundException("Usuário não encontrado.");
        usuario.AlterarSenha(BCrypt.Net.BCrypt.HashPassword(cmd.NovaSenha, workFactor: 12));
        repo.Atualizar(usuario);
        await repo.SalvarAsync(ct);
    }
}

public class ListarUsuariosHandler(IUsuarioRepository repo) : IRequestHandler<ListarUsuariosQuery, IEnumerable<UsuarioDto>>
{
    public async Task<IEnumerable<UsuarioDto>> Handle(ListarUsuariosQuery _, CancellationToken ct)
        => (await repo.ListarAsync(ct)).Select(UsuarioMapper.ToDto);
}

public class ObterUsuarioPorIdHandler(IUsuarioRepository repo) : IRequestHandler<ObterUsuarioPorIdQuery, UsuarioDto?>
{
    public async Task<UsuarioDto?> Handle(ObterUsuarioPorIdQuery q, CancellationToken ct)
    {
        var u = await repo.ObterPorIdAsync(q.Id, ct);
        return u is null ? null : UsuarioMapper.ToDto(u);
    }
}

// ── Validators ────────────────────────────────────────────────────────────────
public class CriarUsuarioCommandValidator : AbstractValidator<CriarUsuarioCommand>
{
    public CriarUsuarioCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Senha).NotEmpty().MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Senha deve conter letra maiúscula.")
            .Matches("[0-9]").WithMessage("Senha deve conter número.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Senha deve conter caractere especial.");
    }
}

public class TrocarSenhaObrigatorioCommandValidator : AbstractValidator<TrocarSenhaObrigatorioCommand>
{
    public TrocarSenhaObrigatorioCommandValidator()
    {
        RuleFor(x => x.NovaSenha).NotEmpty().MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Senha deve conter letra maiúscula.")
            .Matches("[0-9]").WithMessage("Senha deve conter número.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Senha deve conter caractere especial.");
    }
}
