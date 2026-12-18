namespace SeguroVeiculos.Domain;

/// <summary>Resultado do cálculo do seguro de um veículo.</summary>
public sealed record CalculoSeguro
{
    public const decimal MargemSeguranca = 0.03m;
    public const decimal Lucro = 0.05m;

    /// <summary>Taxa em pontos percentuais (2,5 significa 2,5%).</summary>
    public decimal TaxaRisco { get; }
    public decimal PremioRisco { get; }
    public decimal PremioPuro { get; }

    /// <summary>Valor final do seguro.</summary>
    public decimal PremioComercial { get; }

    private CalculoSeguro(decimal taxaRisco, decimal premioRisco, decimal premioPuro, decimal premioComercial)
    {
        TaxaRisco = taxaRisco;
        PremioRisco = premioRisco;
        PremioPuro = premioPuro;
        PremioComercial = premioComercial;
    }

    public static CalculoSeguro Calcular(decimal valorVeiculo)
    {
        Veiculo.ValidarValor(valorVeiculo);

        var taxaRisco = valorVeiculo * 5 / (2 * valorVeiculo);
        var premioRisco = taxaRisco / 100 * valorVeiculo;
        var premioPuro = premioRisco * (1 + MargemSeguranca);

        // O enunciado escreve "LUCRO * Prêmio Puro", mas o exemplo (257,50 -> 270,37)
        // só é obtido acrescentando o lucro ao prêmio puro.
        var premioComercial = premioPuro * (1 + Lucro);

        return new CalculoSeguro(
            taxaRisco,
            TruncarCentavos(premioRisco),
            TruncarCentavos(premioPuro),
            TruncarCentavos(premioComercial));
    }

    // O exemplo do enunciado trunca os centavos: 270,375 -> 270,37.
    private static decimal TruncarCentavos(decimal valor) =>
        decimal.Round(valor, 2, MidpointRounding.ToZero);
}
