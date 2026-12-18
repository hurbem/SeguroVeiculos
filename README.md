# Seguro de Veículos

API REST em .NET que calcula, grava e pesquisa seguros de veículos.

## Como executar

Pré-requisitos: [.NET SDK 10](https://dotnet.microsoft.com/download) ou superior e Docker.

```bash
docker compose up -d --wait                      # Oracle (1521) e serviço de segurados (3001)
dotnet run --project src/SeguroVeiculos.Api      # API (5080); cria a tabela ao iniciar
```

Documentação interativa: <http://localhost:5080/scalar>

Testes de unidade (não precisam do Docker):

```bash
dotnet test
```

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/seguros/calculo` | Calcula o seguro, sem gravar |
| POST | `/api/seguros` | Busca o segurado pelo CPF, calcula e grava o seguro |
| GET | `/api/seguros/{id}` | Consulta um seguro |
| GET | `/api/seguros?cpf={cpf}` | Pesquisa os seguros de um segurado |
| GET | `/api/seguros/relatorios/medias` | Relatório de médias aritméticas em JSON |

```bash
curl http://localhost:5080/api/seguros \
  -H 'Content-Type: application/json' \
  -d '{"cpf":"529.982.247-25","veiculo":{"valor":10000,"marcaModelo":"Fiat Uno"}}'
```

CPFs fictícios disponíveis no mock: `52998224725`, `11144477735`, `12345678909` e `98765432100`
(em [mock/segurados.json](mock/segurados.json)).

## Arquitetura

```
Api ──► Infrastructure ──► Application ──► Domain
```

- **Domain**: entidades, regras de validação e o cálculo. Não depende de nenhum pacote.
- **Application**: casos de uso e as interfaces de que eles precisam (`ISeguroRepository`, `ISeguradoGateway`).
- **Infrastructure**: implementa essas interfaces com EF Core/Oracle e HTTP.
- **Api**: controllers, tradução de erros para HTTP e composição das dependências.

## Decisões

- **Prêmio comercial.** O enunciado traz a fórmula `LUCRO * Prêmio Puro`, que resultaria em R$ 12,87,
  mas o exemplo chega a R$ 270,37. Foi seguido o exemplo: `Prêmio Puro * (1 + LUCRO)`.
- **Centavos.** O exemplo leva 270,375 a 270,37, portanto os valores são truncados. O cálculo usa a precisão
  completa, e só os resultados são truncados.
- **Dados do segurado.** Nome e idade vêm do serviço REST, e o seguro guarda uma cópia deles
  como estavam na contratação.
- **Oracle.** O `docker-compose.yml` usa o Oracle Database Free 23, que também roda em ARM. O SQL é gerado em modo de
  compatibilidade com o 21c. Para usar outra instância, altere `ConnectionStrings:Oracle`
  (no XE 21c, o serviço padrão é `XEPDB1`).
- **Visual Studio.** O .NET 10 exige o Visual Studio 2026 ou o VS Code; o Visual Studio 2019 só vai até o .NET 5.
