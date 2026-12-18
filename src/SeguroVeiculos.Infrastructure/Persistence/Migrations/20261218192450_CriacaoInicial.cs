using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SeguroVeiculos.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SEGUROS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    CRIADO_EM = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: false),
                    PREMIO_COMERCIAL = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    PREMIO_PURO = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    PREMIO_RISCO = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false),
                    TAXA_RISCO = table.Column<decimal>(type: "DECIMAL(9,4)", precision: 9, scale: 4, nullable: false),
                    SEGURADO_CPF = table.Column<string>(type: "NVARCHAR2(11)", maxLength: 11, nullable: false),
                    SEGURADO_IDADE = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SEGURADO_NOME = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    VEICULO_MARCA_MODELO = table.Column<string>(type: "NVARCHAR2(120)", maxLength: 120, nullable: false),
                    VEICULO_VALOR = table.Column<decimal>(type: "DECIMAL(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SEGUROS", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SEGUROS");
        }
    }
}
