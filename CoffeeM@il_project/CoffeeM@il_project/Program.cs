using CoffeeM_il_project.Components;
using CoffeeM_il_project.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- SECCIÓN 1: PERSISTENCIA DE DATOS ---
// Lee la cadena de conexión de appsettings.json y configura Entity Framework con SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// --- SECCIÓN 2: SERVICIOS DE ESTADO Y UI ---
// Scoped: Se crea una instancia por cada conexión de usuario. 
// Mantiene el carrito vivo mientras el cliente navega.
builder.Services.AddScoped<CartService>();

// Inicializa la librería de componentes Blazor Bootstrap
builder.Services.AddBlazorBootstrap();

// Configura los servicios necesarios para el renderizado de Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Gestiona la identidad y el rol del usuario durante su visita
builder.Services.AddScoped<UserSession>();

var app = builder.Build();

// --- SECCIÓN 3: MIDDLEWARE Y PIPELINE DE SOLICITUDES ---
// Configuración de seguridad y manejo de errores para el entorno de producción
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection(); // Fuerza el uso de conexiones seguras (SSL)
app.UseAntiforgery();      // Protege contra ataques de falsificación de solicitudes

// SECCIÓN: MAPEADO DE RECURSOS
app.MapStaticAssets(); // Optimización de archivos estáticos en .NET 8

// Define el componente 'App' como la raíz y activa el modo servidor interactivo
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.UseStaticFiles(); // Habilita la lectura de imágenes y CSS en wwwroot

app.Run(); // Inicia el ciclo de vida del servidor