using EventMe.Application.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace EventMe.Infrastructure.Email;

public class SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task EnviarAsync(string para, string assunto, string corpo, CancellationToken ct = default)
    {
        var section = config.GetSection("Email");
        var host = section["Host"];

        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogWarning("Email não enviado (SMTP não configurado). Para: {Para} | Assunto: {Assunto}", para, assunto);
            return;
        }

        var port = int.Parse(section["Port"] ?? "587");
        var de = section["De"] ?? "noreply@eventme.com.br";
        var nomeRemetente = section["NomeRemetente"] ?? "Event.me";
        var usuario = section["Usuario"];
        var senha = section["Senha"];
        var ssl = bool.Parse(section["Ssl"] ?? "true");

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = ssl,
            Credentials = !string.IsNullOrEmpty(usuario)
                ? new NetworkCredential(usuario, senha)
                : CredentialCache.DefaultNetworkCredentials
        };

        var msg = new MailMessage
        {
            From = new MailAddress(de, nomeRemetente),
            Subject = assunto,
            Body = corpo,
            IsBodyHtml = true
        };
        msg.To.Add(para);

        await client.SendMailAsync(msg, ct);
        logger.LogInformation("Email enviado para {Para} | Assunto: {Assunto}", para, assunto);
    }
}
