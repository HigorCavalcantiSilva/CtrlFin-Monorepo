using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class PersistirOcorrenciasRecorrentes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GastoRecorrenteId",
                table: "Gasto",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GanhoRecorrenteId",
                table: "Ganho",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gasto_GastoRecorrenteId_MesAno",
                table: "Gasto",
                columns: new[] { "GastoRecorrenteId", "MesAno" },
                unique: true,
                filter: "\"GastoRecorrenteId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Ganho_GanhoRecorrenteId_MesAno",
                table: "Ganho",
                columns: new[] { "GanhoRecorrenteId", "MesAno" },
                unique: true,
                filter: "\"GanhoRecorrenteId\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Ganho_GanhoRecorrente_GanhoRecorrenteId",
                table: "Ganho",
                column: "GanhoRecorrenteId",
                principalTable: "GanhoRecorrente",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Gasto_GastoRecorrente_GastoRecorrenteId",
                table: "Gasto",
                column: "GastoRecorrenteId",
                principalTable: "GastoRecorrente",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ganho_GanhoRecorrente_GanhoRecorrenteId",
                table: "Ganho");

            migrationBuilder.DropForeignKey(
                name: "FK_Gasto_GastoRecorrente_GastoRecorrenteId",
                table: "Gasto");

            migrationBuilder.DropIndex(
                name: "IX_Gasto_GastoRecorrenteId_MesAno",
                table: "Gasto");

            migrationBuilder.DropIndex(
                name: "IX_Ganho_GanhoRecorrenteId_MesAno",
                table: "Ganho");

            migrationBuilder.DropColumn(
                name: "GastoRecorrenteId",
                table: "Gasto");

            migrationBuilder.DropColumn(
                name: "GanhoRecorrenteId",
                table: "Ganho");
        }
    }
}
