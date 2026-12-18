using NSubstitute;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Application.Seguros;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.UnitTests.Application;

public class RegistrarSeguroTests
{
    private static readonly Cpf CpfValido = new("52998224725");

    private readonly ISeguradoGateway _segurados = Substitute.For<ISeguradoGateway>();
    private readonly ISeguroRepository _seguros = Substitute.For<ISeguroRepository>();
    private readonly RegistrarSeguro _registrarSeguro;

    public RegistrarSeguroTests() =>
        _registrarSeguro = new RegistrarSeguro(_segurados, _seguros, TimeProvider.System);

    [Fact]
    public async Task Executar_ComSeguradoExistente_CalculaEGravaOSeguro()
    {
        _segurados.ObterPorCpfAsync(CpfValido, Arg.Any<CancellationToken>())
            .Returns(new Segurado("Maria Silva", CpfValido, 35));

        var resposta = await ExecutarAsync(CpfValido.Numero);

        Assert.Equal("Maria Silva", resposta.Segurado.Nome);
        Assert.Equal(270.37m, resposta.Calculo.ValorSeguro);
        await _seguros.Received(1).AdicionarAsync(
            Arg.Is<Seguro>(s => s.Id == resposta.Id && s.Segurado.Cpf == CpfValido),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Executar_ComSeguradoInexistente_NaoGrava()
    {
        await Assert.ThrowsAsync<SeguradoNaoEncontradoException>(() => ExecutarAsync(CpfValido.Numero));

        Assert.Empty(_seguros.ReceivedCalls());
    }

    [Fact]
    public async Task Executar_ComCpfInvalido_NaoConsultaOServicoDeSegurados()
    {
        await Assert.ThrowsAsync<DomainException>(() => ExecutarAsync("123"));

        Assert.Empty(_segurados.ReceivedCalls());
    }

    private Task<SeguroResponse> ExecutarAsync(string cpf) =>
        _registrarSeguro.ExecutarAsync(new RegistrarSeguroCommand(cpf, 10_000m, "Fiat Uno"), CancellationToken.None);
}
