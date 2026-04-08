using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventMe.Application.Common;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; init; } = [];
    public int Total { get; init; }
    public int Pagina { get; init; }
    public int TamanhoPagina { get; init; }
    public int TotalPaginas => TamanhoPagina == 0 ? 0 : (int)Math.Ceiling((double)Total / TamanhoPagina);
}

public class NotFoundException(string mensagem) : Exception(mensagem);
public class ConflictException(string mensagem) : Exception(mensagem);
public class ValidationException(Dictionary<string, string[]> erros) : Exception("Erros de validação.")
{
    public Dictionary<string, string[]> Erros { get; } = erros;
}

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any()) return await next();
        var ctx = new ValidationContext<TRequest>(request);
        var failures = validators.Select(v => v.Validate(ctx))
            .SelectMany(r => r.Errors).Where(f => f != null).ToList();
        if (failures.Count != 0)
            throw new ValidationException(failures
                .GroupBy(f => f.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray()));
        return await next();
    }
}

public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        logger.LogInformation("Executando {Request}", typeof(TRequest).Name);
        var response = await next();
        logger.LogInformation("Concluído {Request}", typeof(TRequest).Name);
        return response;
    }
}
