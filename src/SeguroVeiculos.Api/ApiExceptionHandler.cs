using Microsoft.AspNetCore.Diagnostics;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Application.Seguros;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Api;

/// <summary>Traduz as exceções conhecidas para respostas HTTP; as demais resultam em erro 500.</summary>
internal sealed class ApiExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        int? status = exception switch
        {
            DomainException => StatusCodes.Status400BadRequest,
            SeguradoNaoEncontradoException => StatusCodes.Status422UnprocessableEntity,
            ServicoSeguradosIndisponivelException => StatusCodes.Status503ServiceUnavailable,
            _ => null
        };

        if (status is null)
            return false;

        httpContext.Response.StatusCode = status.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = { Status = status, Detail = exception.Message }
        });
    }
}
