using SeguroVeiculos.Application.Abstractions;
using SeguroVeiculos.Domain;

namespace SeguroVeiculos.Application.Seguros;

public sealed record RegistrarSeguroCommand(string Cpf, decimal ValorVeiculo, string MarcaModelo);

public sealed class SeguradoNaoEncontradoException()
    : Exception("Não há segurado cadastrado com o CPF informado.");

public sealed class RegistrarSeguro(
    ISeguradoGateway segurados,
    ISeguroRepository seguros,
    TimeProvider relogio)
{
    public async Task<SeguroResponse> ExecutarAsync(RegistrarSeguroCommand command, CancellationToken cancellationToken)
    {
        var cpf = new Cpf(command.Cpf);
        var veiculo = new Veiculo(command.ValorVeiculo, command.MarcaModelo);

        var segurado = await segurados.ObterPorCpfAsync(cpf, cancellationToken)
            ?? throw new SeguradoNaoEncontradoException();

        var seguro = new Seguro(veiculo, segurado, relogio.GetUtcNow());
        await seguros.AdicionarAsync(seguro, cancellationToken);

        return SeguroResponse.De(seguro);
    }
}
