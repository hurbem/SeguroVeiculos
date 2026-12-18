using Microsoft.Extensions.DependencyInjection;
using SeguroVeiculos.Application.Seguros;

namespace SeguroVeiculos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services
        .AddSingleton(TimeProvider.System)
        .AddScoped<RegistrarSeguro>()
        .AddScoped<PesquisarSeguros>()
        .AddScoped<GerarRelatorioMedias>();
}
