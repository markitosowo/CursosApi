# CursosApi — Web API de una plataforma de cursos en línea

**Autor:** Marco Antonio Ramírez González — Ingeniería de Software, Universidad de Guanajuato

## Tema del proyecto

API REST para administrar una plataforma de cursos en línea: **categorías** de cursos, **instructores** que los imparten, **cursos**, **alumnos** y sus **inscripciones** (con calificación). Incluye registro/login de **usuarios** con JWT y la conversión del precio de un curso (MXN) a otra moneda consumiendo la API pública de tipos de cambio [Frankfurter](https://frankfurter.dev).

**Stack:** ASP.NET Core 9 · Entity Framework Core 9 (SQL Server) · FluentValidation · JWT Bearer · OpenAPI.

## Tablas

| Tabla | Entidad | Descripción |
|---|---|---|
| `Categorias` | `Categoria` | Agrupa cursos (Programación, Diseño, …) |
| `Instructores` | `Instructor` | Persona que imparte cursos |
| `Cursos` | `Curso` | Curso con precio en MXN y duración; pertenece a una categoría y a un instructor |
| `Alumnos` | `Alumno` | Estudiante de la plataforma |
| `Inscripciones` | `Inscripcion` | Relación alumno–curso con fecha y calificación |
| `Usuarios` | `Usuario` | Cuentas para iniciar sesión (contraseña con hash) |

## Diagrama de tablas

```mermaid
erDiagram
    Categorias ||--o{ Cursos : "1-N"
    Instructores ||--o{ Cursos : "1-N"
    Cursos ||--o{ Inscripciones : "1-N"
    Alumnos ||--o{ Inscripciones : "1-N"

    Categorias {
        int CategoriaId PK
        string Nombre UK
        string Descripcion
    }
    Instructores {
        int InstructorId PK
        string Nombre
        string Email UK
        string Especialidad
    }
    Cursos {
        int CursoId PK
        string Titulo
        string Descripcion
        decimal Precio
        int DuracionHoras
        int CategoriaId FK
        int InstructorId FK
    }
    Alumnos {
        int AlumnoId PK
        string Nombre
        string Email UK
        string Telefono
        int Edad
    }
    Inscripciones {
        int InscripcionId PK
        int AlumnoId FK
        int CursoId FK
        datetime2 FechaInscripcion
        decimal Calificacion
    }
    Usuarios {
        int UsuarioId PK
        string NombreUsuario UK
        string PasswordHash
        datetime2 FechaRegistro
    }
```

Todas las FK usan `DeleteBehavior.Restrict`; la API responde **409 Conflict** si se intenta borrar un registro con hijos (categoría con cursos, curso con inscripciones, etc.).

## Estructura

```
CursosApi/
├── Controllers/    Categorias, Instructores, Cursos, Alumnos, Inscripciones, Auth
├── DTOs/           Dto (salida), InsertDto y UpdateDto por entidad
├── Models/         Entidades + CursosContext (DbContext)
├── Repository/     IRepository<T> / Repository<T> genérico (Get, GetById, Add, Update, Delete, Save)
├── Services/       ICommonService<T,TI,TU> + un servicio por entidad, AuthService, GeneradorToken, TipoCambioService
├── Validators/     FluentValidation (Insert y Update por entidad, Registro y Login)
└── Program.cs
frontend/index.html          Frontend de simulación para probar CORS
postman/CursosApi.postman_collection.json
capturas/                    Evidencias de las pruebas
```

Flujo: **Controller → Service → Repository → DbContext**. Ningún controller usa el `DbContext` y las entidades nunca salen de la API (los servicios mapean a DTOs).

## Endpoints

| Recurso | Endpoints | Protección |
|---|---|---|
| `/api/auth` | `POST registro`, `POST login` (devuelve JWT) | Pública |
| `/api/categorias` | GET, GET `{id}`, POST, PUT `{id}`, DELETE `{id}` | Pública |
| `/api/instructores` | GET, GET `{id}`, POST, PUT `{id}`, DELETE `{id}` | Pública |
| `/api/cursos` | GET, GET `{id}`, POST, PUT `{id}`, DELETE `{id}`, GET `{id}/precio?moneda=USD` | Pública |
| `/api/alumnos` | GET, GET `{id}`, POST, PUT `{id}`, DELETE `{id}` | `[Authorize]` |
| `/api/inscripciones` | GET, GET `{id}`, POST, PUT `{id}`, DELETE `{id}` | `[Authorize]` |

Códigos: **200** OK · **201** Created (`CreatedAtAction`) · **400** validación / FK inexistente / duplicado · **401** sin token o login incorrecto · **404** id inexistente · **409** borrar con registros relacionados.

## Inyección de dependencias: dónde se usa cada ciclo de vida

| Ciclo de vida | Registro | Por qué |
|---|---|---|
| **Singleton** | `AddSingleton<IGeneradorToken, GeneradorToken>()` | No guarda estado por petición; solo lee la configuración JWT y firma tokens, así que una sola instancia para toda la app es suficiente. |
| **Scoped** | `AddDbContext<CursosContext>`, `AddScoped(typeof(IRepository<>), typeof(Repository<>))`, `AddKeyedScoped<ICommonService<…>>` (5 servicios), `AddScoped<IAuthService, AuthService>()`, validators de FluentValidation | Una instancia por petición HTTP: comparten el mismo `DbContext` y la lista `Errors` del servicio pertenece solo a esa petición. |
| **Transient** | `AddTransient<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>()` y el cliente tipado `AddHttpClient<ITipoCambioService, TipoCambioService>` | Objetos ligeros que se crean cada vez que se piden; `AddHttpClient` registra el cliente tipado como transient y reutiliza los handlers internamente. |

**Keyed services:** los 5 servicios CRUD se registran con `AddKeyedScoped` (`"categoriaService"`, `"instructorService"`, `"cursoService"`, `"alumnoService"`, `"inscripcionService"`) y cada controller los recibe con `[FromKeyedServices("…")]`.

## Configuración (`appsettings.json`)

- `ConnectionStrings:CursosConnection` — cadena de conexión a SQL Server.
- `Jwt` — `Key`, `Issuer`, `Audience`, `ExpiraMinutos` (Program.cs y `GeneradorToken` los leen de aquí).
- `ApisExternas:TipoCambioUrl` — `BaseAddress` del `HttpClient`.
- `Cors:OrigenesPermitidos` — orígenes de la política `PoliticaFrontend` (`WithOrigins`, sin `AllowAnyOrigin`).

## Cómo correrlo

Requisitos: .NET 9 SDK, SQL Server (o LocalDB) y la herramienta de EF:

```bash
dotnet tool install --global dotnet-ef
```

1. Ajusta `ConnectionStrings:CursosConnection` en `CursosApi/appsettings.json`.
   Con LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=CursosDb;Trusted_Connection=True;TrustServerCertificate=True`
2. Crea y aplica la migración:
   ```bash
   cd CursosApi
   dotnet ef migrations add Inicial
   dotnet ef database update
   ```
3. Confía en el certificado de desarrollo y levanta la API con HTTPS:
   ```bash
   dotnet dev-certs https --trust
   dotnet run --launch-profile https
   ```
   La API queda en `https://localhost:7180` y el documento OpenAPI en `https://localhost:7180/openapi/v1.json`.

### Postman

Importa `postman/CursosApi.postman_collection.json` y ejecútala en orden con el **Collection Runner**. La colección guarda el token y los ids creados en variables de colección. Si Postman rechaza el certificado, desactiva *Settings → SSL certificate verification*. Para repetir la corrida completa, borra la base (`dotnet ef database drop`) y vuelve a aplicar la migración, porque el registro de `admin` solo funciona la primera vez.

### Frontend de simulación (CORS)

```bash
cd frontend
python -m http.server 5500
```

Abre `http://localhost:5500` (o usa Live Server de VS Code en el puerto 5500).

- **Antes:** quita `http://localhost:5500` de `Cors:OrigenesPermitidos`, reinicia la API y presiona *GET /api/categorias*: el navegador bloquea la respuesta (error de CORS en consola).
- **Después:** vuelve a agregar el origen, reinicia y repite: responde 200 y la respuesta trae `Access-Control-Allow-Origin: http://localhost:5500`. Después haz registro → login → *GET /api/alumnos* para probar el endpoint protegido desde el navegador.

## Capturas

En `capturas/` están las evidencias:

- Códigos 200, 201, 400, 404 (y 401/409) por entidad desde Postman.
- Headers CORS en Postman (origen permitido vs no permitido y preflight `OPTIONS`).
- Frontend antes (bloqueado por CORS) y después (respuesta correcta).
- Consumo de la API externa (`/api/cursos/{id}/precio?moneda=USD`).
