using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Application.Abstractions;

public interface ISeguroRepository
{
    Task AdicionarAsync(Seguro seguro, CancellationToken cancellationToken);
    Task<Seguro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Seguro>> PesquisarPorCpfAsync(Cpf cpf, CancellationToken cancellationToken);
    Task<TotaisSeguros> ObterTotaisAsync(CancellationToken cancellationToken);
}

public sealed record TotaisSeguros(
    int Quantidade,
    decimal ValorVeiculo,
    decimal PremioRisco,
    decimal PremioPuro,
    decimal PremioComercial);
