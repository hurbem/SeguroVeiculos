using Microsoft.AspNetCore.Mvc;
using SeguroVeiculos.Application.Seguros;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Api.Controllers;

public sealed record CalcularSeguroRequest(decimal ValorVeiculo);

public sealed record RegistrarSeguroRequest(string Cpf, VeiculoRequest Veiculo);

public sealed record VeiculoRequest(decimal Valor, string MarcaModelo);

[ApiController]
[Route("api/seguros")]
[Produces("application/json")]
public sealed class SegurosController : ControllerBase
{
    [HttpPost("calculo")]
    [EndpointSummary("Calcula o valor do seguro, sem gravar")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<CalculoResponse> Calcular(CalcularSeguroRequest request) =>
        CalculoResponse.De(CalculoSeguro.Calcular(request.ValorVeiculo));

    [HttpPost]
    [EndpointSummary("Calcula e grava um seguro")]
    [ProducesResponseType<SeguroResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<SeguroResponse>> Registrar(
        RegistrarSeguroRequest request,
        [FromServices] RegistrarSeguro registrarSeguro,
        CancellationToken cancellationToken)
    {
        var command = new RegistrarSeguroCommand(request.Cpf, request.Veiculo.Valor, request.Veiculo.MarcaModelo);
        var seguro = await registrarSeguro.ExecutarAsync(command, cancellationToken);

        return CreatedAtAction(nameof(ObterPorId), new { id = seguro.Id }, seguro);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Consulta um seguro pelo identificador")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SeguroResponse>> ObterPorId(
        Guid id,
        [FromServices] PesquisarSeguros pesquisarSeguros,
        CancellationToken cancellationToken)
    {
        var seguro = await pesquisarSeguros.PorIdAsync(id, cancellationToken);
        return seguro is null ? NotFound() : seguro;
    }

    [HttpGet]
    [EndpointSummary("Pesquisa os seguros de um segurado pelo CPF")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<SeguroResponse>>> PesquisarPorCpf(
        [FromQuery] string cpf,
        [FromServices] PesquisarSeguros pesquisarSeguros,
        CancellationToken cancellationToken) =>
        Ok(await pesquisarSeguros.PorCpfAsync(cpf, cancellationToken));

    [HttpGet("relatorios/medias")]
    [EndpointSummary("Relatório com as médias aritméticas dos seguros")]
    public async Task<ActionResult<RelatorioMediasResponse>> RelatorioMedias(
        [FromServices] GerarRelatorioMedias gerarRelatorioMedias,
        CancellationToken cancellationToken) =>
        await gerarRelatorioMedias.ExecutarAsync(cancellationToken);
}
