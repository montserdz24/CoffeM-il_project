Coffee M@il - Sistema de Gestión de Cafetería
La aplicación permite desde la toma de pedidos personalizados hasta la administración avanzada de inventarios y usuarios en tiempo real.

Tecnologías Utilizadas
-Plataforma: .NET 9 (SDK 9.0.308)
-Framework: ASP.NET Core Blazor utilizando el modelo Interactive Server.
Nota: Se eligió el modelo Server sobre WebAssembly para permitir una conexión directa y segura con la base de datos sin exponer la lógica de negocio en el navegador.
-Base de Datos: Microsoft SQL Server
-UI: Blazor Bootstrap e iconos estilizados.
-Blazor Bootstrap e iconos estilizados para componentes funcionales.
-Diseño: CSS3 personalizado con estilo Glassmorphism (Efecto esmerilado).

Arquitectura y Gestión del Negocio
-El sistema está diseñado para manejar el flujo completo de una cafetería bajo una arquitectura de Servidor Interactivo:
-Gestión de Ventas: Catálogo dinámico organizado por categorías (Bebidas Calientes, Frías y Postres).
-Personalización: Sistema de pedidos que permite elegir variantes (leche, endulzante, tamaño) procesado instantáneamente mediante SignalR.
-Administración: Panel privado para el control de inventarios, donde se monitorea el stock y se gestionan los roles de usuario (Admin/Cliente) mediante la clase UserSession.
-Persistencia: Todos los movimientos se registran de forma inmutable en la base de datos local CoffeeMailDB.
