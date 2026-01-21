namespace CoffeeM_il_project.Data
{
    public class UserSession
    {
        // Nueva propiedad para el nombre
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public string Rol { get; set; } = "Cliente";
        public bool EstaLogueado { get; set; } = false;

        // Evento para avisar a los componentes que la sesión cambió
        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        // Actualizado para recibir 3 parámetros
        public void Login(string nombre, string email, string rol)
        {
            Nombre = nombre;
            Email = email;
            Rol = rol;
            EstaLogueado = true;
            NotifyStateChanged();
        }

        public void Logout()
        {
            Nombre = null;
            Email = null;
            Rol = "Cliente";
            EstaLogueado = false;
            NotifyStateChanged();
        }
    }
}