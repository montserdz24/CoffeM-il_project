using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeMil_project.Migrations
{
    /// <summary>
    /// Evolución del esquema: Incorporación de atributos de personalización para productos.
    /// </summary>
    public partial class ActualizarCamposBebida : Migration
    {
        /// <summary>
        /// Operación UP: Modificaciones aplicadas a la tabla 'Productos'.
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Renombrado semántico: 'Stock' cambia a 'Cantidad' para alinearse con el modelo de pedido
            migrationBuilder.RenameColumn(
                name: "Stock",
                table: "Productos",
                newName: "Cantidad");

            // Inserción de columna para el nivel de azúcar o tipo de endulzante
            migrationBuilder.AddColumn<string>(
                name: "Endulzante",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Inserción de columna para la capacidad o volumen (Chico, Mediano, Grande)
            migrationBuilder.AddColumn<string>(
                name: "Tamaño",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Inserción de columna opcional para variantes lácteas (Soya, Almendra, etc.)
            migrationBuilder.AddColumn<string>(
                name: "TipoLeche",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <summary>
        /// Operación DOWN: Reversión de los cambios para restaurar el esquema original.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eliminación de los nuevos atributos de personalización
            migrationBuilder.DropColumn(
                name: "Endulzante",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Tamaño",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "TipoLeche",
                table: "Productos");

            // Restauración del nombre original de la columna de inventario
            migrationBuilder.RenameColumn(
                name: "Cantidad",
                table: "Productos",
                newName: "Stock");
        }
    }
}