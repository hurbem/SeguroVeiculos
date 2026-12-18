using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Infrastructure.Persistence;

internal sealed class SeguroConfiguration : IEntityTypeConfiguration<Seguro>
{
    public void Configure(EntityTypeBuilder<Seguro> builder)
    {
        builder.ToTable("SEGUROS");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("ID").ValueGeneratedNever();
        builder.Property(s => s.CriadoEm).HasColumnName("CRIADO_EM");

        builder.ComplexProperty(s => s.Veiculo, veiculo =>
        {
            veiculo.Property(v => v.Valor).HasColumnName("VEICULO_VALOR").HasPrecision(18, 2);
            veiculo.Property(v => v.MarcaModelo).HasColumnName("VEICULO_MARCA_MODELO")
                .HasMaxLength(Veiculo.TamanhoMaximoMarcaModelo);
        });

        builder.ComplexProperty(s => s.Segurado, segurado =>
        {
            segurado.Property(s => s.Nome).HasColumnName("SEGURADO_NOME").HasMaxLength(Segurado.TamanhoMaximoNome);
            segurado.Property(s => s.Cpf).HasColumnName("SEGURADO_CPF").HasMaxLength(11)
                .HasConversion(cpf => cpf.Numero, numero => new Cpf(numero));
            segurado.Property(s => s.Idade).HasColumnName("SEGURADO_IDADE");
        });

        builder.ComplexProperty(s => s.Calculo, calculo =>
        {
            calculo.Property(c => c.TaxaRisco).HasColumnName("TAXA_RISCO").HasPrecision(9, 4);
            calculo.Property(c => c.PremioRisco).HasColumnName("PREMIO_RISCO").HasPrecision(18, 2);
            calculo.Property(c => c.PremioPuro).HasColumnName("PREMIO_PURO").HasPrecision(18, 2);
            calculo.Property(c => c.PremioComercial).HasColumnName("PREMIO_COMERCIAL").HasPrecision(18, 2);
        });
    }
}
