namespace SeguroVeiculos.Domain;

/// <summary>CPF válido, armazenado somente com dígitos.</summary>
public sealed record Cpf
{
    private const int Tamanho = 11;

    public string Numero { get; }

    public Cpf(string numero)
    {
        var digitos = (numero ?? string.Empty).Trim().Replace(".", "").Replace("-", "");

        if (!EhValido(digitos))
            throw new DomainException("CPF inválido.");

        Numero = digitos;
    }

    public override string ToString() => Numero;

    private static bool EhValido(string digitos) =>
        digitos.Length == Tamanho
        && digitos.All(char.IsAsciiDigit)
        && digitos.Distinct().Count() > 1
        && CalcularDigito(digitos[..9]) == digitos[9]
        && CalcularDigito(digitos[..10]) == digitos[10];

    private static char CalcularDigito(string parcial)
    {
        var pesoInicial = parcial.Length + 1;
        var soma = parcial.Select((c, i) => (c - '0') * (pesoInicial - i)).Sum();
        var resto = soma % 11;

        return (char)('0' + (resto < 2 ? 0 : 11 - resto));
    }
}
