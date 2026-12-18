namespace SeguroVeiculos.Domain;

public sealed record Segurado
{
    public const int TamanhoMaximoNome = 150;
    private const int IdadeMaxima = 130;

    public string Nome { get; }
    public Cpf Cpf { get; }
    public int Idade { get; }

    public Segurado(string nome, Cpf cpf, int idade)
    {
        if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length > TamanhoMaximoNome)
            throw new DomainException($"O nome do segurado é obrigatório e deve ter até {TamanhoMaximoNome} caracteres.");

        if (idade is < 0 or > IdadeMaxima)
            throw new DomainException("A idade do segurado é inválida.");

        Nome = nome.Trim();
        Cpf = cpf;
        Idade = idade;
    }
}
