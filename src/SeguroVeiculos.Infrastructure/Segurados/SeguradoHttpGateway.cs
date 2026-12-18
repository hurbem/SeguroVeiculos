using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Infrastructure.Segurados;

internal sealed class SeguradoHttpGateway(HttpClient httpClient) : ISeguradoGateway
{
    public async Task<Segurado?> ObterPorCpfAsync(Cpf cpf, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync($"segurados/{cpf.Numero}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            var dados = await response.Content.ReadFromJsonAsync<SeguradoDto>(cancellationToken)
                ?? throw new JsonException("Resposta vazia.");

            return new Segurado(dados.Nome, cpf, dados.Idade);
        }
        catch (Exception ex) when (EhFalhaDoServico(ex, cancellationToken))
        {
            throw new ServicoSeguradosIndisponivelException(ex);
        }
    }

    // Um cancelamento que não partiu de quem chamou é o timeout do HttpClient.
    private static bool EhFalhaDoServico(Exception ex, CancellationToken cancellationToken) =>
        ex is HttpRequestException or JsonException or DomainException
        || (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    private sealed record SeguradoDto(string Nome, int Idade);
}
