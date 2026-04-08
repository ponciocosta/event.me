namespace EventMe.Application.Common;

public interface IEmailService
{
    Task EnviarAsync(string para, string assunto, string corpo, CancellationToken ct = default);
}
