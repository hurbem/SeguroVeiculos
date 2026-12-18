using SeguroVeiculos.Application.Abstractions;

namespace SeguroVeiculos.Application.Seguros;

public sealed record RelatorioMediasResponse(
    int QuantidadeSeguros,
    decimal MediaValorVeiculo,
    decimal MediaPremioRisco,
    decimal MediaPremioPuro,
    decimal MediaValorSeguro);

public sealed class GerarRelatorioMedias(ISeguroRepository seguros)
{
    public async Task<RelatorioMediasResponse> ExecutarAsync(CancellationToken cancellationToken)
    {
        var totais = await seguros.ObterTotaisAsync(cancellationToken);

        return new RelatorioMediasResponse(
            totais.Quantidade,
            Media(totais.ValorVeiculo, totais.Quantidade),
            Media(totais.PremioRisco, totais.Quantidade),
            Media(totais.PremioPuro, totais.Quantidade),
            Media(totais.PremioComercial, totais.Quantidade));
    }

    private static decimal Media(decimal total, int quantidade) =>
        quantidade == 0 ? 0 : decimal.Round(total / quantidade, 2, MidpointRounding.AwayFromZero);
}
