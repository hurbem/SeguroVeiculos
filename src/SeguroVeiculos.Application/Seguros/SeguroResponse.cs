using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Application.Seguros;

public sealed record SeguroResponse(
    Guid Id,
    VeiculoResponse Veiculo,
    SeguradoResponse Segurado,
    CalculoResponse Calculo,
    DateTimeOffset CriadoEm)
{
    public static SeguroResponse De(Seguro seguro) => new(
        seguro.Id,
        new VeiculoResponse(seguro.Veiculo.Valor, seguro.Veiculo.MarcaModelo),
        new SeguradoResponse(seguro.Segurado.Nome, seguro.Segurado.Cpf.Numero, seguro.Segurado.Idade),
        CalculoResponse.De(seguro.Calculo),
        seguro.CriadoEm);
}

public sealed record VeiculoResponse(decimal Valor, string MarcaModelo);

public sealed record SeguradoResponse(string Nome, string Cpf, int Idade);

public sealed record CalculoResponse(
    decimal TaxaRiscoPercentual,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial,
    decimal ValorSeguro)
{
    public static CalculoResponse De(CalculoSeguro calculo) => new(
        calculo.TaxaRisco,
        calculo.PremioRisco,
        calculo.PremioPuro,
        calculo.PremioComercial,
        ValorSeguro: calculo.PremioComercial);
}
