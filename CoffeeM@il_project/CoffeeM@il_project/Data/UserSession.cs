namespace CoffeeM_il_project.Data
{
    /// <summary>
    /// Servicio encargado de mantener el estado de autenticación y el perfil del usuario activo.
    /// Proporciona los datos necesarios para la personalización de la interfaz y el control de acceso.
    /// </summary>
    public class UserSession
    {
        // --- SECCIÓN 1: PROPIEDADES DE IDENTIDAD ---

        // Almacena el nombre del usuario para mostrar saludos personalizados (ej: "Hola, Juan")
        public string? Nombre { get; set; }

        // Identificador único del usuario utilizado en el sistema
        public string? Email { get; set; }

        // Define el nivel de privilegios del usuario dentro de la aplicación ("Admin" o "Cliente")
        public string Rol { get; set; } = "Cliente";

        // Bandera booleana que indica si existe una sesión activa actualmente
        public bool EstaLogueado { get; set; } = false;

        // --- SECCIÓN 2: GESTIÓN DE NOTIFICACIONES (REACTIVIDAD) ---

        // Evento que permite a componentes como el NavMenu actualizarse cuando el usuario entra o sale
        public event Action? OnChange;

        /// <summary>
        /// Invoca el evento OnChange para avisar a los suscriptores que los datos de sesión han variado.
        /// </summary>
        private void NotifyStateChanged() => OnChange?.Invoke();

        // --- SECCIÓN 3: MÉTODOS DE CONTROL DE ACCESO ---

        /// <summary>
        /// Establece las credenciales del usuario y activa el estado de autenticación.
        /// </summary>
        /// <param name="nombre">Nombre a mostrar en la interfaz.</param>
        /// <param name="email">Correo electrónico de identidad.</param>
        /// <param name="rol">Privilegio asignado en la base de datos.</param>
        public void Login(string nombre, string email, string rol)
        {
            Nombre = nombre;
            Email = email;
            Rol = rol;
            EstaLogueado = true;

            // Notifica el cambio para que la interfaz se refresque (ej: mostrar botón Cerrar Sesión)
            NotifyStateChanged();
        }

        /// <summary>
        /// Limpia todas las credenciales y restablece los valores por defecto del sistema.
        /// </summary>
        public void Logout()
        {
            Nombre = null;
            Email = null;
            Rol = "Cliente"; // Restablece al rol con menos privilegios
            EstaLogueado = false;

            // Notifica el cambio para que la interfaz se refresque (ej: mostrar botón Iniciar Sesión)
            NotifyStateChanged();
        }
    }
}