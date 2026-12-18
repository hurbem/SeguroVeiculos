using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Infrastructure.Persistence;
using SeguroVeiculos.Infrastructure.Segurados;

namespace SeguroVeiculos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Oracle")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:Oracle.");
        var urlSegurados = configuration["ServicoSegurados:BaseUrl"]
            ?? throw new InvalidOperationException("Configure ServicoSegurados:BaseUrl.");

        services.AddDbContext<SeguroDbContext>(options => options.UseOracle(
            connectionString,
            oracle => oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21)));
        services.AddScoped<ISeguroRepository, SeguroRepository>();

        services.AddHttpClient<ISeguradoGateway, SeguradoHttpGateway>(client =>
        {
            client.BaseAddress = new Uri(urlSegurados);
            client.Timeout = TimeSpan.FromSeconds(10);
        })
        .RemoveAllLoggers(); // A URL contém o CPF, que não deve ir para os logs.

        return services;
    }

    public static async Task AplicarMigracoesAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<SeguroDbContext>().Database.MigrateAsync();
    }
}
