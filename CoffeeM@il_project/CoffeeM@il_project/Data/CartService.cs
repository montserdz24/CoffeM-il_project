namespace CoffeeM_il_project.Data
{
    /// <summary>
    /// Servicio Singleton/Scoped que gestiona el estado del carrito en tiempo real.
    /// Funciona como la "memoria a corto plazo" de la compra actual.
    /// </summary>
    public class CartService
    {
        // SECCIÓN 1: ALMACENAMIENTO DINÁMICO
        // Lista privada que contiene los objetos CartItem con sus respectivas personalizaciones
        public List<CartItem> Items { get; private set; } = new();

        // SECCIÓN 2: PATRÓN OBSERVADOR (REACTIVIDAD)
        // Evento que permite a los componentes (como el icono del carrito) 
        // enterarse de que algo cambió y refrescar su interfaz automáticamente.
        public event Action? OnChange;

        /// <summary>
        /// Lógica de inserción inteligente: Valida duplicados exactos 
        /// (mismo producto Y misma personalización) para decidir si sumar o agregar.
        /// </summary>
        public void AgregarProducto(CatalogoProductos producto, int cantidad, string tamaño, string leche, string endulzante)
        {
            // Verificación técnica de unicidad: Compara ID, tamaño, leche y endulzante.
            var itemExistente = Items.FirstOrDefault(i =>
                i.ProductoId == producto.Id &&
                i.Tamaño == tamaño &&
                i.Leche == leche &&
                i.Endulzante == endulzante);

            if (itemExistente != null)
            {
                // CASO A: El usuario agregó exactamente el mismo café (se incrementa el contador)
                itemExistente.Cantidad += cantidad;
            }
            else
            {
                // CASO B: Es un producto nuevo o una personalización diferente (se crea una línea nueva)
                Items.Add(new CartItem
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = cantidad,
                    Tamaño = tamaño,
                    Leche = leche,
                    Endulzante = endulzante
                });
            }
            // Sincroniza la interfaz tras la modificación
            NotifyStateChanged();
        }

        // SECCIÓN 3: MÉTODOS DE GESTIÓN DE ESTADO

        // Permite forzar una actualización de la interfaz desde el exterior
        public void ActualizarManual() => NotifyStateChanged();

        // Reinicia el estado del carrito (usado tras finalizar una compra exitosa)
        public void LimpiarCarrito()
        {
            Items.Clear();
            NotifyStateChanged();
        }

        // SECCIÓN 4: PROPIEDADES CALCULADAS (MÉTRICAS)

        // Sumatoria monetaria de todos los ítems considerando sus cantidades
        public decimal Total => Items.Sum(i => i.Precio * i.Cantidad);

        // Sumatoria total de unidades físicas para el globo de notificación en el NavMenu
        public int ConteoProductos => Items.Sum(i => i.Cantidad);

        /// <summary>
        /// Disparador del evento OnChange para notificar a los suscriptores.
        /// </summary>
        private void NotifyStateChanged() => OnChange?.Invoke();
    }

    /// <summary>
    /// Modelo de datos que define la estructura de una línea de pedido en el carrito.
    /// </summary>
    public class CartItem
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        // Atributos de personalización del producto (Variantes)
        public string Tamaño { get; set; } = "Mediano";
        public string Leche { get; set; } = "Entera";
        public string Endulzante { get; set; } = "Sin Azúcar";
    }
}