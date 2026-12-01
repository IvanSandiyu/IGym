using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IGym.Infrastructure.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class OptimizacionesConcurrencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ingresos_SocioId",
                table: "Ingresos");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Pagos",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Membresias",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Ingresos_SocioId_Autorizado_FechaHora",
                table: "Ingresos",
                columns: new[] { "SocioId", "Autorizado", "FechaHora" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ingresos_SocioId_Autorizado_FechaHora",
                table: "Ingresos");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Membresias");

            migrationBuilder.CreateIndex(
                name: "IX_Ingresos_SocioId",
                table: "Ingresos",
                column: "SocioId");
        }
    }
}
