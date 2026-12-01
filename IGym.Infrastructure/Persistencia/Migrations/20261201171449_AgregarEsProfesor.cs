using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IGym.Infrastructure.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class AgregarEsProfesor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsProfesor",
                table: "Socios",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EsProfesor",
                table: "Socios");
        }
    }
}
