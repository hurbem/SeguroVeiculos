using NSubstitute;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Application.Seguros;

namespace SeguroVeiculos.UnitTests.Application;

public class GerarRelatorioMediasTests
{
    private readonly ISeguroRepository _seguros = Substitute.For<ISeguroRepository>();

    [Fact]
    public async Task Executar_ComSeguros_RetornaAsMediasAritmeticas()
    {
        var relatorio = await GerarAsync(new TotaisSeguros(3, 40_000m, 1_000m, 1_030m, 1_081.49m));

        Assert.Equal(new RelatorioMediasResponse(3, 13_333.33m, 333.33m, 343.33m, 360.50m), relatorio);
    }

    [Fact]
    public async Task Executar_SemSeguros_RetornaMediasZeradas()
    {
        var relatorio = await GerarAsync(new TotaisSeguros(0, 0, 0, 0, 0));

        Assert.Equal(new RelatorioMediasResponse(0, 0, 0, 0, 0), relatorio);
    }

    private Task<RelatorioMediasResponse> GerarAsync(TotaisSeguros totais)
    {
        _seguros.ObterTotaisAsync(Arg.Any<CancellationToken>()).Returns(totais);
        return new GerarRelatorioMedias(_seguros).ExecutarAsync(CancellationToken.None);
    }
}
