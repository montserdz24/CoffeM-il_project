using Microsoft.EntityFrameworkCore;

namespace CoffeeM_il_project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CatalogoProductos> CatalogoProductos { get; set; } = default!;
        public DbSet<Producto> Productos { get; set; } = default!;
        public DbSet<Pedido> Pedidos { get; set; } = default!;

        // 4. Nueva tabla para el Login
        public DbSet<Usuario> Usuarios { get; set; } = default!;
    }

    // --- MODELOS DE DATOS EXISTENTES ---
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

    public class CatalogoProductos
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string? Imagen { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Stock { get; set; }
    }

    public class Pedido
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        // Columnas nuevas para separar la información en SQL
        public string ClienteNombre { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        // Aquí solo guardaremos la lista de cafés (ej: "1x Capuchino, 2x Latte")
        public string ProductosDetalle { get; set; } = string.Empty;
    }

    // --- NUEVO MODELO PARA LOGIN ---
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Rol { get; set; } = "Cliente"; // "Admin" o "Cliente"
    }
}