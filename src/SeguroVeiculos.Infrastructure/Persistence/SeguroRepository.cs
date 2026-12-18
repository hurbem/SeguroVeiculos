using Microsoft.EntityFrameworkCore;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Infrastructure.Persistence;

internal sealed class SeguroRepository(SeguroDbContext context) : ISeguroRepository
{
    public async Task AdicionarAsync(Seguro seguro, CancellationToken cancellationToken)
    {
        context.Seguros.Add(seguro);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<Seguro?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Seguros.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Seguro>> PesquisarPorCpfAsync(Cpf cpf, CancellationToken cancellationToken) =>
        await context.Seguros.AsNoTracking()
            .Where(s => s.Segurado.Cpf == cpf)
            .OrderByDescending(s => s.CriadoEm)
            .ToListAsync(cancellationToken);

    // Soma no banco e divide na aplicação: o AVG do Oracle pode devolver mais dígitos do que o decimal do .NET suporta.
    public async Task<TotaisSeguros> ObterTotaisAsync(CancellationToken cancellationToken) =>
        await context.Seguros
            .GroupBy(_ => 1)
            .Select(g => new TotaisSeguros(
                g.Count(),
                g.Sum(s => s.Veiculo.Valor),
                g.Sum(s => s.Calculo.PremioRisco),
                g.Sum(s => s.Calculo.PremioPuro),
                g.Sum(s => s.Calculo.PremioComercial)))
            .SingleOrDefaultAsync(cancellationToken)
        ?? new TotaisSeguros(0, 0, 0, 0, 0);
}
