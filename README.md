# API Movies — Backend

REST API en **ASP.NET Core 8** + **Entity Framework Core** + **SQL Server LocalDB**, con autenticación JWT, control de acceso por roles y sistema de favoritos, puntuaciones y comentarios.

Los dos clientes web que la consumen viven en repositorios aparte:

- Frontend admin: <https://github.com/Alejandro401732/api-movies-admin>
- Frontend público: <https://github.com/Alejandro401732/api-movies-public>

## Stack

- .NET 8 Web API
- Entity Framework Core 8 + SQL Server (LocalDB)
- Autenticación JWT (BCrypt para hashing de contraseñas)
- AutoMapper, Swagger
- Patrón Repository + Service

## Cómo correrlo

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download) y SQL Server LocalDB (viene con Visual Studio o el SQL Server Express).

```
git clone https://github.com/Alejandro401732/api-movies-backend
cd api-movies-backend/API.W.Movies
dotnet run
```

Al primer arranque la API:

1. Aplica las migraciones y crea la base `APIWMovies` en LocalDB.
2. Genera un secreto JWT local (`API.W.Movies/.jwt-secret`, ignorado por git) y lo reutiliza en los siguientes arranques.
3. Crea el usuario admin inicial:
   - Usuario: `admin`
   - Contraseña: `Admin123!`

Queda escuchando en `http://localhost:5299` y `https://localhost:7119`. Swagger en `http://localhost:5299/swagger`.

## Endpoints principales

| Recurso       | Lectura       | Escritura                     |
| ------------- | ------------- | ----------------------------- |
| `Categories`  | público       | requiere rol `Admin`          |
| `Movies`      | público       | requiere rol `Admin`          |
| `Auth`        | `register`, `login`, `me` | —                 |
| `Favorites`   | requiere login | requiere login               |
| `Ratings`     | público (resumen) | requiere login (upsert)   |
| `Comments`    | público (lectura) | requiere login (escribir) <br>borrar: dueño o admin |

## Estructura

```
API.W.Movies/
├── Controllers/
├── DAL/
│   ├── ApplicationDbContext.cs
│   ├── DbInitializer.cs        ← seed del admin
│   └── Models/
│       ├── (entidades)
│       └── Dtos/
├── Repository/      ← patrón Repository
├── Services/        ← lógica de negocio
├── MoviesMapper/    ← AutoMapper profile
├── Migrations/
└── Program.cs
```

## Configuración

`appsettings.json`:
- `ConnectionStrings:SqlConnection` → cadena a LocalDB.
- `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiresMinutes` → tunables.
- `Jwt:Secret` → no está en el archivo. Si no se provee como variable de entorno (`Jwt__Secret`), la API genera uno y lo persiste en `.jwt-secret` (ignorado por git).
- `Admin:Username`, `Admin:Email`, `Admin:Password` → opcionales para personalizar el admin seed.

## Decisiones técnicas destacadas

- Repository + Service para mantener controllers delgados y testables.
- DTOs separados de las entidades (`MovieDto`, `MovieCreateUpdateDto`, etc.) para evitar exponer el modelo de dominio.
- `MovieDto` enriquecido con `averageRating`, `ratingCount` y `commentCount` calculados en una sola pasada por servicio.
- Autenticación stateless con JWT firmado HS256, claim `role` para autorización fina (`[Authorize(Roles = "Admin")]`).
- Migraciones EF Core aplicadas automáticamente al arranque (no requiere `dotnet ef database update` manual).
