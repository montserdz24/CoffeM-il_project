using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeMil_project.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarCamposBebida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Stock",
                table: "Productos",
                newName: "Cantidad");

            migrationBuilder.AddColumn<string>(
                name: "Endulzante",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tamaño",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoLeche",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Endulzante",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Tamaño",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "TipoLeche",
                table: "Productos");

            migrationBuilder.RenameColumn(
                name: "Cantidad",
                table: "Productos",
                newName: "Stock");
        }
    }
}
