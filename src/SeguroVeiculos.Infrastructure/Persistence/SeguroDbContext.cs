using Microsoft.EntityFrameworkCore;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Infrastructure.Persistence;

public sealed class SeguroDbContext(DbContextOptions<SeguroDbContext> options) : DbContext(options)
{
    public DbSet<Seguro> Seguros => Set<Seguro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SeguroDbContext).Assembly);
}
