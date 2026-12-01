using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirRelacionamentoParcelas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gasto_Gasto_GastoId",
                table: "Gasto");

            migrationBuilder.DropIndex(
                name: "IX_Gasto_GastoId",
                table: "Gasto");

            migrationBuilder.Sql(
                "UPDATE \"Gasto\" " +
                "SET \"GastoParcelaInicialId\" = \"GastoId\" " +
                "WHERE \"GastoParcelaInicialId\" IS NULL AND \"GastoId\" <> \"Id\";");

            migrationBuilder.DropColumn(
                name: "GastoId",
                table: "Gasto");

            migrationBuilder.CreateIndex(
                name: "IX_Gasto_GastoParcelaInicialId",
                table: "Gasto",
                column: "GastoParcelaInicialId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gasto_Gasto_GastoParcelaInicialId",
                table: "Gasto",
                column: "GastoParcelaInicialId",
                principalTable: "Gasto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gasto_Gasto_GastoParcelaInicialId",
                table: "Gasto");

            migrationBuilder.DropIndex(
                name: "IX_Gasto_GastoParcelaInicialId",
                table: "Gasto");

            migrationBuilder.AddColumn<int>(
                name: "GastoId",
                table: "Gasto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Gasto_GastoId",
                table: "Gasto",
                column: "GastoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Gasto_Gasto_GastoId",
                table: "Gasto",
                column: "GastoId",
                principalTable: "Gasto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
