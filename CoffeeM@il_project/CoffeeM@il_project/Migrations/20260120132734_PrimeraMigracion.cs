using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeMil_project.Migrations
{
    /// <summary>
    /// Clase parcial que define la evolución inicial del esquema de la base de datos.
    /// </summary>
    public partial class PrimeraMigracion : Migration
    {
        /// <summary>
        /// Operación UP: Define los cambios que se aplicarán a la base de datos SQL.
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Crea la tabla física "Productos" en el servidor
            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    // Define 'Id' como Clave Primaria con Auto-incremento (Identity)
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    // Columna de texto para el nombre del café o snack
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Columna numérica para el costo comercial
                    Precio = table.Column<double>(type: "float", nullable: false),

                    // Columna entera para el control de existencias
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    // Establece la restricción de integridad de la PK
                    table.PrimaryKey("PK_Productos", x => x.Id);
                });
        }

        /// <summary>
        /// Operación DOWN: Define cómo revertir este cambio si algo sale mal.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Elimina la tabla de la base de datos para volver al estado anterior
            migrationBuilder.DropTable(
                name: "Productos");
        }
    }
}