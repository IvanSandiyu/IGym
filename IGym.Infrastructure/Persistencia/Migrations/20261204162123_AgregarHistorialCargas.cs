using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IGym.Infrastructure.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class AgregarHistorialCargas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrosCarga",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SocioId = table.Column<int>(type: "int", nullable: false),
                    RutinaId = table.Column<int>(type: "int", nullable: true),
                    RutinaEjercicioId = table.Column<int>(type: "int", nullable: true),
                    RutinaNombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    EjercicioId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Grupo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Musculo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Equipo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Repeticiones = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosCarga", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrosCarga_Socios_SocioId",
                        column: x => x.SocioId,
                        principalTable: "Socios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosCarga_SocioId_EjercicioId_FechaCreacion",
                table: "RegistrosCarga",
                columns: new[] { "SocioId", "EjercicioId", "FechaCreacion" });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosCarga_SocioId_FechaCreacion",
                table: "RegistrosCarga",
                columns: new[] { "SocioId", "FechaCreacion" });

            // Punto de partida: guardamos una foto de las cargas que ya existen
            // para que el historial no arranque vacío para los socios actuales.
            migrationBuilder.Sql(@"
INSERT INTO RegistrosCarga
    (SocioId, RutinaId, RutinaEjercicioId, RutinaNombre, EjercicioId, Nombre,
     Grupo, Musculo, Equipo, Peso, Repeticiones, FechaCreacion)
SELECT
    r.SocioId, r.Id, e.Id, r.Nombre, e.EjercicioId, e.Nombre,
    e.Grupo, e.Musculo, e.Equipo, e.Peso, e.Repeticiones, GETUTCDATE()
FROM RutinaEjercicios e
INNER JOIN Rutinas r ON r.Id = e.RutinaId
WHERE e.Peso > 0 OR e.Repeticiones > 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrosCarga");
        }
    }
}
