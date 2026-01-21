namespace CoffeeM_il_project.Data
{
    public class CartService
    {
        // Esta es la lista "en memoria" que guardará los cafés y comida seleccionados
        public List<CartItem> Items { get; private set; } = new();

        // Este evento es MUY IMPORTANTE: avisará al NavMenu que el contador debe subir
        public event Action? OnChange;

        public void AgregarProducto(CatalogoProductos producto, int cantidad)
        {
            var itemExistente = Items.FirstOrDefault(i => i.ProductoId == producto.Id);

            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
            }
            else
            {
                Items.Add(new CartItem
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = cantidad
                });
            }
            NotifyStateChanged();
        }

        // Método nuevo para que los botones de + y - actualicen el total
        public void ActualizarManual()
        {
            NotifyStateChanged();
        }

        public void LimpiarCarrito()
        {
            Items.Clear();
            NotifyStateChanged();
        }

        public decimal Total => Items.Sum(i => i.Precio * i.Cantidad);
        public int ConteoProductos => Items.Sum(i => i.Cantidad);

        private void NotifyStateChanged() => OnChange?.Invoke();
    }

    public class CartItem
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}