namespace SeguroVeiculos.Domain;

public sealed class Seguro
{
    public Guid Id { get; private set; }
    public Veiculo Veiculo { get; private set; }
    public Segurado Segurado { get; private set; }
    public CalculoSeguro Calculo { get; private set; }
    public DateTimeOffset CriadoEm { get; private set; }

    public Seguro(Veiculo veiculo, Segurado segurado, DateTimeOffset criadoEm)
    {
        Id = Guid.CreateVersion7(criadoEm);
        Veiculo = veiculo;
        Segurado = segurado;
        Calculo = CalculoSeguro.Calcular(veiculo.Valor);
        CriadoEm = criadoEm;
    }

    // Usado pelo mecanismo de persistência para reconstruir a entidade.
    private Seguro()
    {
        Veiculo = null!;
        Segurado = null!;
        Calculo = null!;
    }
}
