using SeguroVeiculos.Domain;

namespace SeguroVeiculos.UnitTests.Domain;

public class CpfTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    public void Construtor_ComCpfValido_MantemSomenteDigitos(string numero) =>
        Assert.Equal("52998224725", new Cpf(numero).Numero);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("52998224724")]
    [InlineData("11111111111")]
    [InlineData("5299822472a")]
    public void Construtor_ComCpfInvalido_LancaDomainException(string? numero) =>
        Assert.Throws<DomainException>(() => new Cpf(numero!));
}
