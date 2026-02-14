using Microsoft.EntityFrameworkCore;

namespace CoffeeM_il_project.Data
{
    /// <summary>
    /// Contexto de la base de datos: Define la conexión y las tablas disponibles en SQL Server.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // --- MAPEO DE TABLAS (DbSets) ---

        // Tabla para el inventario maestro de productos disponibles
        public DbSet<CatalogoProductos> CatalogoProductos { get; set; } = default!;

        // Tabla temporal para el procesamiento de ítems individuales
        public DbSet<Producto> Productos { get; set; } = default!;

        // Tabla histórica de transacciones y logística de entregas
        public DbSet<Pedido> Pedidos { get; set; } = default!;

        // Tabla de credenciales y perfiles de usuario para el sistema de Login
        public DbSet<Usuario> Usuarios { get; set; } = default!;
    }

    // --- SECCIÓN: MODELOS DE DATOS (POCO Classes) ---

    /// <summary>
    /// Representa un ítem configurado dentro de un carrito de compras.
    /// </summary>
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tamaño { get; set; } = string.Empty;
        public string Endulzante { get; set; } = "Sin Azúcar";
        public string? TipoLeche { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }

    /// <summary>
    /// Definición estructural de los productos en el catálogo maestro e inventario.
    /// </summary>
    public class CatalogoProductos
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string? Imagen { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Stock { get; set; } // Control de existencias físicas
    }

    /// <summary>
    /// Registro final de una venta, incluyendo datos de envío y serialización de productos.
    /// </summary>
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // Datos de logística y contacto del cliente
        public string ClienteNombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        // Almacena el desglose de productos como texto (ej: "1x Capuchino, 2x Latte")
        public string ProductosDetalle { get; set; } = string.Empty;
    }

    /// <summary>
    /// Entidad para la gestión de acceso y roles (RBAC) en la aplicación.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Almacena la credencial de acceso
        public string Rol { get; set; } = "Cliente"; // Determina privilegios ("Admin" o "Cliente")
    }
}