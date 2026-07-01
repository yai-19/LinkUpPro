# LinkUpPro
**Red social interactiva y juego Battleship multijugador seguro.**

---

# Equipo de Desarrollo

| Nombre | Matrícula |
|---------|-----------|
| Aliandy Jiménez | 2025-1018 |
| Waldin Ceballos | 2025-1112 |
| Yailyn Santana | 2025-1104 |

---

# Descripción General

LinkUpPro es una aplicación web desarrollada con **ASP.NET Core MVC (.NET 9)** que integra una red social moderna con el clásico juego estratégico **Battleship**.

La plataforma permite a los usuarios:

- Crear publicaciones con texto, imágenes y videos de YouTube.
- Reaccionar, comentar y responder comentarios.
- Agregar amigos y controlar la privacidad de sus publicaciones.
- Jugar partidas de Battleship en tableros de **12 × 12** con un sistema de turnos seguro.

Además, incorpora medidas de seguridad para proteger tanto la información de los usuarios como la integridad de las partidas.

---

# Tecnologías Utilizadas

| Tecnología | Uso |
|------------|-----|
| .NET 9 / ASP.NET Core MVC | Framework principal |
| Entity Framework Core | ORM Code First |
| SQL Server | Base de datos |
| Bootstrap 5 | Diseño responsivo |
| CSS Vanilla | Estilos personalizados |
| ASP.NET Core Identity | Autenticación y autorización |

---

# Arquitectura

El proyecto implementa **Onion Architecture**, separando claramente las responsabilidades del sistema.

```
LinkUpPro
│
├── LinkUpPro.Core.Domain
├── LinkUpPro.Core.Application
├── LinkUpPro.Infrastructure.Persistence
├── LinkUpPro.Infrastructure.Identity
├── LinkUpPro.Infrastructure.Shared
└── LinkUpPro.App
```

## LinkUpPro.Core.Domain

Contiene:

- Entidades del dominio
- Interfaces de repositorios
- Enumeraciones
- Objetos de valor

**No posee dependencias de infraestructura.**

---

## LinkUpPro.Core.Application

Contiene:

- Servicios
- DTOs
- ViewModels
- Validaciones
- AutoMapper

Depende únicamente de:

```
LinkUpPro.Core.Domain
```

---

## LinkUpPro.Infrastructure.Persistence

Contiene:

- DbContext
- Repositorios
- Configuración Fluent API
- Migraciones
- Acceso a SQL Server

Depende de:

```
LinkUpPro.Core.Domain
```

---

## LinkUpPro.Infrastructure.Identity

Contiene:

- IdentityContext
- Registro
- Login
- Roles
- Gestión de usuarios

Depende de:

```
LinkUpPro.Core.Domain
```

---

## LinkUpPro.Infrastructure.Shared

Contiene servicios compartidos como:

- Envío de correos SMTP
- Utilidades

Depende de:

```
LinkUpPro.Core.Domain
```

---

## LinkUpPro.App

Proyecto MVC que contiene:

- Controllers
- Views Razor
- Middlewares
- Configuración del contenedor IoC
- Archivos estáticos

Depende de:

- Core.Application
- Infrastructure.Persistence
- Infrastructure.Identity

---

# Funcionalidades

## Red Social

- Publicaciones con texto.
- Imágenes.
- Videos de YouTube.
- Publicaciones públicas.
- Publicaciones solo para amigos.
- Reacciones (Me gusta, Me encanta, etc.).
- Comentarios.
- Respuestas anidadas.
- Notificaciones.
- Solicitudes de amistad.

---

## Battleship

- Creación de partidas.
- Emparejamiento entre usuarios.
- Tablero de **12 × 12**.
- Posicionamiento interactivo de barcos.
- Sistema estricto de turnos.
- Abandono automático tras **48 horas** de inactividad.
- Historial de partidas.

---

# Seguridad

El sistema implementa seguridad en múltiples niveles.

## Protección CSRF

Todas las acciones **POST** utilizan:

```csharp
[ValidateAntiForgeryToken]
```

---

## Prevención de XSS

Todas las entradas del usuario son sanitizadas antes de almacenarse.

---

## Privacidad del juego

Durante una partida activa:

- No es posible visualizar la posición de los barcos del oponente.
- Solo pueden consultarse tableros completos una vez finalizada la partida.

---

# Requisitos

- Visual Studio 2022 o superior
- .NET 9 SDK
- SQL Server o LocalDB
- Entity Framework CLI

Instalar la herramienta:

```bash
dotnet tool install --global dotnet-ef
```

---

# Configuración

Editar:

```
LinkUpPro.App/appsettings.json
```

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=LinkUpProDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "EmailSettings": {
    "Servidor": "smtp.gmail.com",
    "Puerto": 587,
    "CorreoRemitente": "tu_correo@gmail.com",
    "NombreRemitente": "LinkUpPro",
    "Contrasena": "tu_app_password"
  }
}
```

---

# Aplicar Migraciones

Ejecutar desde la raíz del proyecto:

```bash
dotnet ef database update \
--project LinkUpPro.Infrastructure.Persistence \
--startup-project LinkUpPro.App \
--context LinkUpProDbContext
```

Luego:

```bash
dotnet ef database update \
--project LinkUpPro.Infrastructure.Identity \
--startup-project LinkUpPro.App \
--context IdentityContext
```

---

# Estructura del Proyecto

```text
LinkUpPro/
├── LinkUpPro.Core.Domain/
│   ├── Common/
│   ├── Entities/
│   └── Interfaces/
│
├── LinkUpPro.Core.Application/
│   ├── Dtos/
│   ├── Interfaces/
│   ├── Services/
│   └── ViewModels/
│
├── LinkUpPro.Infrastructure.Persistence/
│   ├── Contexts/
│   ├── EntitiesConfigurations/
│   ├── Migrations/
│   └── Repositories/
│
├── LinkUpPro.Infrastructure.Identity/
│   ├── Contexts/
│   ├── Migrations/
│   └── Services/
│
├── LinkUpPro.Infrastructure.Shared/
│   └── Services/
│
└── LinkUpPro.App/
    ├── Controllers/
    ├── Middlewares/
    ├── Views/
    └── wwwroot/
```

---

# Características Principales

- Arquitectura Onion.
- ASP.NET Core MVC (.NET 9).
- Entity Framework Core.
- SQL Server.
- ASP.NET Core Identity.
- Bootstrap 5.
- Sistema de amigos.
- Red social.
- Juego Battleship.
- Protección contra CSRF.
- Prevención de XSS.
- Historial de partidas.
- Sistema de notificaciones.
- Diseño responsivo.
