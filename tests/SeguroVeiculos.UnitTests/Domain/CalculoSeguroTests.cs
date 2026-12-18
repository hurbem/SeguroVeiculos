using SeguroVeiculos.Domain;

namespace SeguroVeiculos.UnitTests.Domain;

public class CalculoSeguroTests
{
    [Fact]
    public void Calcular_ComExemploDoEnunciado_RetornaOsValoresEsperados()
    {
        var calculo = CalculoSeguro.Calcular(10_000m);

        Assert.Equal(2.5m, calculo.TaxaRisco);
        Assert.Equal(250.00m, calculo.PremioRisco);
        Assert.Equal(257.50m, calculo.PremioPuro);
        Assert.Equal(270.37m, calculo.PremioComercial);
    }

    [Theory]
    [InlineData("0.01", "0.00")]
    [InlineData("20000", "540.75")]
    [InlineData("10001", "270.40")] // arredondar a cada etapa resultaria em 270,39
    [InlineData("85990.90", "2324.97")]
    [InlineData("999999999.99", "27037499.99")]
    public void Calcular_TruncaCentavosSomenteNoResultado(string valorVeiculo, string esperado)
    {
        var calculo = CalculoSeguro.Calcular(Decimal(valorVeiculo));

        Assert.Equal(Decimal(esperado), calculo.PremioComercial);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("1000000000")]
    [InlineData("100.001")]
    public void Calcular_ComValorInvalido_LancaDomainException(string valorVeiculo) =>
        Assert.Throws<DomainException>(() => CalculoSeguro.Calcular(Decimal(valorVeiculo)));

    private static decimal Decimal(string valor) =>
        decimal.Parse(valor, System.Globalization.CultureInfo.InvariantCulture);
}
