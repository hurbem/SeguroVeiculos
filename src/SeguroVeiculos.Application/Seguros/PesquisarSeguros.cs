using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Application.Seguros;

public sealed class PesquisarSeguros(ISeguroRepository seguros)
{
    public async Task<SeguroResponse?> PorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var seguro = await seguros.ObterPorIdAsync(id, cancellationToken);
        return seguro is null ? null : SeguroResponse.De(seguro);
    }

    public async Task<IReadOnlyList<SeguroResponse>> PorCpfAsync(string cpf, CancellationToken cancellationToken)
    {
        var encontrados = await seguros.PesquisarPorCpfAsync(new Cpf(cpf), cancellationToken);
        return encontrados.Select(SeguroResponse.De).ToList();
    }
}
