using SeguroVeiculos.Domain;

namespace SeguroVeiculos.UnitTests.Domain;

public class SeguroTests
{
    private static readonly Cpf CpfValido = new("52998224725");

    [Fact]
    public void Construtor_CalculaOSeguroPeloValorDoVeiculo()
    {
        var seguro = new Seguro(
            new Veiculo(10_000m, "Fiat Uno"),
            new Segurado("Maria Silva", CpfValido, 35),
            DateTimeOffset.UnixEpoch);

        Assert.NotEqual(Guid.Empty, seguro.Id);
        Assert.Equal(CalculoSeguro.Calcular(10_000m), seguro.Calculo);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Veiculo_SemMarcaModelo_LancaDomainException(string marcaModelo) =>
        Assert.Throws<DomainException>(() => new Veiculo(10_000m, marcaModelo));

    [Theory]
    [InlineData("", 35)]
    [InlineData("Maria Silva", -1)]
    [InlineData("Maria Silva", 131)]
    public void Segurado_ComDadosInvalidos_LancaDomainException(string nome, int idade) =>
        Assert.Throws<DomainException>(() => new Segurado(nome, CpfValido, idade));
}
