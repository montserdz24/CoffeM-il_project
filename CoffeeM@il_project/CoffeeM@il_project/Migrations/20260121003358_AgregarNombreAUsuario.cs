using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeMil_project.Migrations
{
    /// <summary>
    /// Migración de Consolidación: Establece las entidades principales del ecosistema Coffee M@il.
    /// </summary>
    public partial class AgregarNombreAUsuario : Migration
    {
        /// <summary>
        /// Operación UP: Ejecuta la creación de tablas y ajuste de precisión financiera.
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // MEJORA DE PRECISIÓN: Se cambia el tipo de dato de 'Precio' de double (float) a decimal(18,2)
            // Esto es vital para evitar errores de redondeo en transacciones monetarias.
            migrationBuilder.AlterColumn<decimal>(
                name: "Precio",
                table: "Productos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            // CREACIÓN: Tabla 'CatalogoProductos'
            // Almacena la oferta base de la cafetería con soporte para imágenes y categorías.
            migrationBuilder.CreateTable(
                name: "CatalogoProductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Categoria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogoProductos", x => x.Id);
                });

            // CREACIÓN: Tabla 'Pedidos'
            // Registra el histórico de ventas y el resumen serializado de productos comprados.
            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductosResumen = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                });

            // CREACIÓN: Tabla 'Usuarios'
            // Implementa el soporte para el campo 'Nombre' junto con las credenciales de acceso.
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });
        }

        /// <summary>
        /// Operación DOWN: Revierte el esquema al estado de la migración anterior.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eliminación de las tablas maestras creadas
            migrationBuilder.DropTable(name: "CatalogoProductos");
            migrationBuilder.DropTable(name: "Pedidos");
            migrationBuilder.DropTable(name: "Usuarios");

            // Reversión de la precisión de 'Precio' al tipo de dato float original
            migrationBuilder.AlterColumn<double>(
                name: "Precio",
                table: "Productos",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}