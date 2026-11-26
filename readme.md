# 20263 – API del Recetario (Backend)

API REST desarrollada con **ASP.NET Core (.NET 10)** para gestionar un recetario: usuarios, ingredientes, categorías, recetas y comentarios. Usa **Entity Framework Core** para acceder a la base de datos y **JWT** para la autenticación.

Este proyecto es consumido por el frontend [`2026recetafrontsegundo`](https://github.com/kraitaser/2026recetafrontsegundo) (Blazor Server).

---

## Tabla de contenido

1. [Características](#características)
2. [Tecnologías y librerías](#tecnologías-y-librerías)
3. [Requisitos previos](#requisitos-previos)
4. [Instalación y configuración](#instalación-y-configuración)
5. [Ejecución](#ejecución)
6. [Migraciones de base de datos](#migraciones-de-base-de-datos)
7. [Endpoints](#endpoints)
8. [Modelo de datos](#modelo-de-datos)
9. [Flujo de una petición](#flujo-de-una-petición)
10. [Autenticación](#autenticación)
11. [Estado del proyecto y pendientes](#estado-del-proyecto-y-pendientes)
12. [Descripción de los archivos](#descripción-de-los-archivos)

---

## Características

- Registro e inicio de sesión de usuarios con **ASP.NET Identity**.
- Autenticación mediante **tokens JWT** (vigencia de 30 días) y renovación de token.
- CRUD completo de **ingredientes**, **categorías** y **recetas**.
- Las recetas incluyen ingredientes con cantidad y unidad, y pertenecen a una o varias categorías.
- **Comentarios** en recetas (publicar requiere sesión iniciada).
- Validación automática de los datos de entrada con *Data Annotations*.
- Migraciones aplicadas automáticamente al iniciar la aplicación.
- Documentación interactiva de los endpoints con **Scalar** (solo en desarrollo).

---

## Tecnologías y librerías

| Librería | Para qué sirve |
|---|---|
| `AutoMapper` | Mapea objetos de un tipo a otro (entidades ↔ DTOs) |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | Autenticación con tokens JWT |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Gestión de usuarios y roles; crea las tablas `AspNetUsers`, `AspNetRoles`, `AspNetUserClaims`, etc. |
| `Microsoft.AspNetCore.Mvc.NewtonsoftJson` | Serialización JSON con Newtonsoft.Json |
| `Microsoft.AspNetCore.OpenApi` | Genera la especificación OpenAPI de la API |
| `Microsoft.EntityFrameworkCore` | ORM para interactuar con la base de datos |
| `Microsoft.EntityFrameworkCore.SqlServer` | Proveedor de EF Core para SQL Server (**el que usa `Program.cs`**) |
| `Microsoft.EntityFrameworkCore.Tools` | Comandos de migraciones (`Add-Migration`, `Update-Database`) |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | Proveedor para PostgreSQL (referenciado, actualmente no se usa en `Program.cs`) |
| `Scalar.AspNetCore` | Interfaz web para probar los endpoints, similar a Postman |

---

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local, Express, LocalDB o remoto)
- Visual Studio 2026 o la CLI de `dotnet`
- (Opcional) herramienta de EF Core por CLI: `dotnet tool install --global dotnet-ef`

---

## Instalación y configuración

1. Clona el repositorio:

   ```bash
   git clone https://github.com/kraitaser/20263.git
   cd 20263
   ```

2. Crea el archivo `20263/appsettings.json` (no está incluido en el repositorio porque contiene secretos):

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=Recetario;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "LlaveJWT": "una-clave-secreta-larga-de-al-menos-32-caracteres",
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning"
       }
     },
     "AllowedHosts": "*"
   }
   ```

   | Clave | Descripción |
   |---|---|
   | `ConnectionStrings:DefaultConnection` | Cadena de conexión a SQL Server |
   | `LlaveJWT` | Clave simétrica con la que se firman los tokens. **Debe mantenerse secreta** y no subirse a GitHub |

   > Alternativa recomendada en desarrollo: guardar los secretos con `dotnet user-secrets` en lugar de un archivo.

3. Restaura las dependencias:

   ```bash
   dotnet restore
   ```

---

## Ejecución

```bash
dotnet run --project 20263/20263.csproj --launch-profile https
```

| Perfil | URL |
|---|---|
| `http` | `http://localhost:5035` |
| `https` | `https://localhost:7031` |

Al arrancar, la aplicación aplica las migraciones pendientes y crea la base de datos si no existe.

En entorno **Development** puedes probar los endpoints desde Scalar: `https://localhost:7031/scalar/v1`.

---

## Migraciones de base de datos

Desde la *Package Manager Console* de Visual Studio:

```powershell
Add-Migration NombreDeLaMigracion
Update-Database
```

O desde la CLI:

```bash
dotnet ef migrations add NombreDeLaMigracion --project 20263
dotnet ef database update --project 20263
```

---

## Endpoints

Todas las rutas empiezan por `/api`. Documentación detallada con ejemplos de JSON en [`API.md`](API.md).

### Cuentas

| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| POST | `/api/Accounts/register` | No | Registra un usuario y devuelve un token |
| POST | `/api/Accounts/login` | No | Inicia sesión y devuelve un token |
| GET | `/api/Accounts` | Sí | Renueva el token |

### Ingredientes, categorías y recetas

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/{recurso}` | Lista todos |
| GET | `/api/{recurso}/{id}` | Obtiene uno por id |
| GET | `/api/{recurso}/{name}` | Obtiene uno por nombre (solo letras) |
| POST | `/api/{recurso}` | Crea uno |
| PUT | `/api/{recurso}/{id}` | Actualiza uno |
| DELETE | `/api/{recurso}/{id}` | Elimina uno |

Donde `{recurso}` es `Ingredients`, `Categories` o `Recipes`.

### Comentarios

| Método | Ruta | Auth | Descripción |
|---|---|---|---|
| GET | `/api/Recipes/{recipeId}/comments` | No | Lista los comentarios de una receta |
| POST | `/api/Recipes/{recipeId}/comments` | Sí | Publica un comentario |

### Ejemplo: crear una receta

```http
POST /api/Recipes
Content-Type: application/json

{
  "name": "Pan casero",
  "description": "Pan sencillo para el desayuno",
  "ingredients": [
    { "ingredientId": 1, "quantity": 500, "unit": "g" }
  ],
  "categoryIds": [1]
}
```

---

## Modelo de datos

```
AspNetUsers (ApplicationUser) 1 ─────── * RecipeComments * ─────── 1 Recipes
                                                                      │ *
                                                    ┌─────────────────┴───────────────┐
                                                    │ *                               │ *
                                            RecipeIngredients                  RecipeCategories
                                         (Quantity, Unit) │ *                         │ *
                                                          │ 1                         │ 1
                                                     Ingredients                  Categories
```

- **Recipes ↔ Ingredients**: muchos a muchos con datos adicionales (`Quantity`, `Unit`) en la tabla `RecipeIngredients`, cuya clave primaria es compuesta (`RecipeId` + `IngredientId`).
- **Recipes ↔ Categories**: muchos a muchos mediante la tabla `RecipeCategories`.
- **Borrado**: al eliminar una receta se eliminan en cascada sus ingredientes asociados y comentarios. No se puede eliminar un ingrediente en uso (`Restrict`).
- `Name` es único en `Recipes`, `Ingredients` y `Categories`.

---

## Flujo de una petición

```
Petición HTTP
  → UseHttpsRedirection
  → UseAuthentication   (valida el token Bearer)
  → UseAuthorization    (comprueba permisos del endpoint)
  → Controlador
       1. El JSON se convierte en un DTO (model binding)
       2. Se validan los datos (400 si son inválidos)
       3. Se aplica la lógica (ej. comprobar que existan ingredientes y categorías)
       4. EF Core lee o escribe en la base de datos
       5. La entidad se convierte en DTO de respuesta
  → Respuesta JSON
```

---

## Autenticación

1. El cliente llama a `register` o `login` con email y contraseña.
2. El servidor valida las credenciales con ASP.NET Identity (las contraseñas se guardan como hash).
3. `BuildToken` genera un JWT con los *claims* del usuario (email, id, roles), firmado con HMAC-SHA256 y la clave `LlaveJWT`.
4. El cliente envía el token en cada petición protegida:

   ```http
   Authorization: Bearer <token>
   ```

Respuesta de autenticación:

```json
{
  "token": "eyJhbGciOi...",
  "expiration": "2026-12-26T12:00:00Z",
  "userId": "..."
}
```

---

## Estado del proyecto y pendientes

- Solo `GET /api/Accounts` y `POST /api/Recipes/{id}/comments` exigen autenticación. Crear, editar y eliminar recetas, categorías e ingredientes **no tiene `[Authorize]` todavía**.
- Las rutas por nombre (`{name:alpha}`) solo aceptan letras.
- `RegisterUserDTO` (con `DisplayName`) existe pero el registro actual usa `UserCredentialsDTO` y asigna el email como nombre visible.
- Hay un paquete de PostgreSQL referenciado, pero la aplicación está configurada para SQL Server.
- La migración `AddRecipeComments` no tiene su archivo `.Designer.cs`, por lo que EF Core la ignora; la tabla de comentarios la crea `SyncApplicationDbContextModel`. Conviene eliminar la migración huérfana para evitar confusiones.

---

## Descripción de los archivos

### Raíz del repositorio

`20263.slnx`
- archivo de solución de Visual Studio; agrupa el proyecto `20263`

`readme.md`
- este documento

`API.md`
- referencia de los endpoints con ejemplos de peticiones y respuestas JSON

`.gitignore` / `.gitattributes`
- indican qué archivos no se suben a Git (binarios, `bin/`, `obj/`, etc.) y cómo se normalizan los finales de línea

`.github/copilot-instructions.md`
- instrucciones de contexto para GitHub Copilot

`20263.zip` / `20263 (2).zip`
- copias comprimidas del proyecto; no son necesarias para ejecutarlo y pueden eliminarse del repositorio

### Carpeta `20263/` (proyecto principal)

`20263.csproj`
- define el framework (`net10.0`), activa los tipos *nullable* y lista los paquetes NuGet usados

`Program.cs`
- punto de entrada; configura los servicios y el *pipeline* de la aplicación
- servicios registrados:
  - `AddControllers`: habilita los controladores
  - `AddIdentity<ApplicationUser, IdentityRole>`: gestión de usuarios con almacenamiento en EF Core
  - `AddDbContext<ApplicationDbContext>`: conexión a SQL Server con la cadena `DefaultConnection`
  - `AddAuthentication(...).AddJwtBearer(...)`: valida los tokens (firma y expiración, sin margen de tolerancia)
  - `AddAutoMapper`: registra los perfiles de mapeo
  - `AddOpenApi`: documentación OpenAPI
- al iniciar ejecuta `MigrateAsync()` para aplicar migraciones pendientes
- en desarrollo habilita Scalar para probar los endpoints

`appsettings.json` *(no versionado)*
- contiene la cadena de conexión y la llave JWT (`LlaveJWT`), que es la clave simétrica usada para firmar los tokens y debe mantenerse secreta
- configura el nivel de logs y los hosts permitidos

`appsettings.Development.json`
- configuración específica del entorno de desarrollo (nivel de logs)

`20263.http`
- archivo para probar peticiones desde Visual Studio; actualmente solo trae el ejemplo de plantilla

`.git-ignore`
- archivo de exclusión adicional dentro del proyecto

`Properties/launchSettings.json`
- perfiles de ejecución: `http` (puerto 5035) y `https` (puertos 7031 y 5035)

#### `Model/` – Entidades (representan las tablas)

`ApplicationUser.cs`
- representa a los usuarios; hereda de `IdentityUser`
- permite agregar propiedades propias; actualmente tiene `DisplayName` y `CreatedAtUtc`

`Category.cs`
- entidad categoría: `Id`, `Name` (2–60 caracteres), `Description` (opcional), `CreatedAtUtc` y la lista de recetas
- `Id` se detecta automáticamente como llave primaria (autoincremental); el `?` en `string?` indica que la propiedad es opcional

`Ingredient.cs`
- entidad ingrediente: `Id`, `Name`, `Description`, `CreatedAtUtc`

`Recipe.cs`
- entidad receta; contiene colecciones de `RecipeIngredients`, `Categories` y `Comments`

`RecipeIngredient.cs`
- tabla intermedia receta–ingrediente; guarda además `Quantity` y `Unit`

`RecipeComment.cs`
- comentario de un usuario sobre una receta (`Text`, `CreatedAtUtc`, `RecipeId`, `UserId`)

#### `Context/`

`ApplicationDbContext.cs`
- clase que representa la conexión con la base de datos y hereda de `IdentityDbContext<ApplicationUser>`
- si hubiera más de una base de datos habría un contexto por cada una
- el constructor recibe `options` y se lo pasa a la clase padre; si no, no funciona
- `OnModelCreating` configura tablas, longitudes máximas, índices únicos, claves compuestas, relaciones y comportamiento de borrado; debe llamar primero a `base.OnModelCreating(builder)` para conservar la configuración de Identity
- las propiedades `DbSet<T>` se nombran en plural y representan las tablas (en el código se usa la clase en singular y en la base de datos la tabla en plural)

#### `DTOs/` – Objetos de transferencia de datos

`Categories/CategoryDTO.cs`
- `CategoryDTO` (respuesta), `CategoryCreateDto` y `CategoryUpdateDto` (entrada con validaciones)

`Ingredients/IngredientDTO.cs`
- `IngredientDTO`, `IngredientCreateDto`, `IngredientUpdateDto` e `IngredientQuantityDTO` (ingrediente con cantidad y unidad dentro de una receta)

`Recipes/RecipeDTO.cs`
- `RecipeDTO` (respuesta con ingredientes, ids de categorías y comentarios), `RecipeCreateDto`, `RecipeUpdateDto`, `RecipeIngredientInputDto`, `RecipeCommentDTO` y `RecipeCommentCreateDto`

`Identity/UserCredentialsDTO.cs`
- email y contraseña; se usa en `register` y `login`

`Identity/RegisterUserDTO.cs`
- variante de registro que incluye `DisplayName`; está definida pero ningún controlador la utiliza todavía

`Identity/AuthenticationResponseDTO.cs`
- respuesta enviada al autenticarse: token JWT, fecha de expiración e id del usuario

#### `Controllers/` – Definen los endpoints

`AccountsController.cs`
- recibe por inyección de dependencias `UserManager`, `SignInManager`, `IConfiguration` e `IMapper`
- `register`: crea el usuario (método asíncrono) y devuelve un token
- `login`: valida credenciales con `PasswordSignInAsync`
- `Renew` (GET): genera un token nuevo para un usuario autenticado
- `BuildToken` es privado para que no sea accesible como endpoint; arma los claims, firma y devuelve el JWT

`CategoriesController.cs`
- endpoints: `GET`, `GET {id}`, `GET {name}`, `POST`, `PUT {id}`, `DELETE {id}`
- `SaveChangesAsync()` es necesario para que los cambios se guarden en la base de datos

`IngredientsController.cs`
- mismo CRUD para ingredientes; usa AutoMapper para convertir entre entidades y DTOs

`RecipesController.cs`
- CRUD de recetas con carga de relaciones (`Include` / `ThenInclude`)
- `LoadRelations` valida que no haya ingredientes repetidos y que ingredientes y categorías existan
- incluye los endpoints de comentarios; publicar exige token JWT

#### `Utils/`

`AutoMapperProfiles.cs`
- configura AutoMapper: indica cómo convertir entidades a DTOs y viceversa (por ejemplo `Category` ↔ `CategoryDTO`)

#### `Migrations/`

- historial versionado del esquema de la base de datos (`Add-Migration` crea, `Update-Database` aplica)

| Archivo | Contenido |
|---|---|
| `20260929154012_prueba4` | Esquema inicial: tablas de Identity (`AspNetUsers`, `AspNetRoles`, etc.) y `Categories` |
| `20261015155751_ingredientesYRecetas` | Crea las tablas `Ingredients` y `Recipes` |
| `20261021155343_ncomohacerqueestojale` | Migración vacía (no modifica el esquema) |
| `20261110164902_AddRecipeIngredientsAndCategories` | Crea `RecipeIngredients` y `RecipeCategories` |
| `20261111120000_AddRecipeComments` | Define la tabla `RecipeComments`, pero **no tiene archivo `.Designer.cs` con el atributo `[Migration]`**, por lo que EF Core no la detecta ni la ejecuta |
| `20261117070206_SyncApplicationDbContextModel` | Crea la tabla `RecipeComments` (es la migración que realmente la aplica) |
| `ApplicationDbContextModelSnapshot.cs` | Foto del modelo actual que EF Core compara al crear nuevas migraciones |

Los archivos `*.Designer.cs` son generados automáticamente y no deben editarse.

#### `Frontend/` (material de integración)

`BACKEND_ENDPOINTS.md`
- documento de integración con los endpoints, autenticación y formatos de datos para quien construye el cliente

`recipe-comments-api.ts`
- cliente de ejemplo en TypeScript para consumir recetas y comentarios