using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Application.Abstractions;

/// <summary>Acesso ao serviço externo que mantém os dados dos segurados.</summary>
public interface ISeguradoGateway
{
    /// <returns>O segurado, ou <c>null</c> quando não existir.</returns>
    /// <exception cref="ServicoSeguradosIndisponivelException" />
    Task<Segurado?> ObterPorCpfAsync(Cpf cpf, CancellationToken cancellationToken);
}

public sealed class ServicoSeguradosIndisponivelException(Exception? innerException = null)
    : Exception("O serviço de segurados está indisponível ou respondeu de forma inesperada.", innerException);
