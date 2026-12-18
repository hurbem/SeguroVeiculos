namespace SeguroVeiculos.Domain;

public sealed record Veiculo
{
    public const int TamanhoMaximoMarcaModelo = 120;
    public const decimal ValorMaximo = 999_999_999.99m;

    public decimal Valor { get; }
    public string MarcaModelo { get; }

    public Veiculo(decimal valor, string marcaModelo)
    {
        ValidarValor(valor);

        if (string.IsNullOrWhiteSpace(marcaModelo) || marcaModelo.Trim().Length > TamanhoMaximoMarcaModelo)
            throw new DomainException($"A marca/modelo do veículo é obrigatória e deve ter até {TamanhoMaximoMarcaModelo} caracteres.");

        Valor = valor;
        MarcaModelo = marcaModelo.Trim();
    }

    internal static void ValidarValor(decimal valor)
    {
        if (valor is <= 0 or > ValorMaximo)
            throw new DomainException("O valor do veículo deve ser maior que zero e menor que R$ 1 bilhão.");

        if (decimal.Round(valor, 2) != valor)
            throw new DomainException("O valor do veículo deve ter no máximo duas casas decimais.");
    }
}
