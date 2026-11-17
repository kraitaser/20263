# Proyecto 20263

librerias
- `AutoMapper`
	- funciona para mapear objetos de un tipo a otro (DTOs, entidades, etc.)
- `Microsoft.AspNetCore.Authentication.JwtBearer`
	- permite la autenticación mediante tokens JWT en ASP.NET Core
- `Microsoft.AspNetCore.Identity`
	- proporciona la implementación de Identity para Entity Framework Core y nos crea las distintas tablas necesarias para su funcionamiento (AspNetUsers, AspNetRoles, AspNetClaims, AspNetUsersRoles, AspNetUserClaims)
- `Microsoft.AspNetCore.Mvc.NewtonsoftJson`
	- permite serializar y deserializar objetos JSON usando Newtonsoft.Json en lugar del serializador predeterminado de .NET Core
- `Microsoft.AspNetCore.OpenApi`
	- nos permite probar los endpoints de nuestra API mediante Swagger UI, que genera documentación interactiva de la API
- `Microsoft.EntityFrameworkCore`
	-nos proporciona el orm Entity Framework Core para interactuar con bases de datos relacionales
- `Npgsql.EntityFrameworkCore.PostgreSQL`
	-nos traduce el lenguaje de C# a SQL para interactuar con bases de datos PostgreSQL
- `Scalar.AspNetCore`
	- nos permite probar los endpoints con una pagina web de prueba, similar a Postman, pero integrada en la aplicación

`program.cs`
- Configura servicios y middleware de la aplicación.
	- Servicios:
		- `AddDbContext<ApplicationDbContext>`: configura el contexto de base de datos con SQL Server.
		- `AddIdentity<ApplicationUser, IdentityRole>`: configura Identity para la gestión de usuarios.
		- `AddAuthentication(JwtBearerDefaults.AuthenticationScheme)`: configura la autenticación JWT.
		- `AddAuthorization()`: habilita la autorización basada en roles y políticas.
		- `AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())`: registra AutoMapper.	

`appsettings.json`
- en este archivo se encuentra la cadena de conexion de base de datos y la llave jwt, que es la clave simétrica usada para firmar los tokens JWT. Esta clave debe mantenerse secreta y no compartirse públicamente
- tambien se configura el nivel de logueo de la aplicacion, que puede ser `Information`, `Warning`, `Error` o `Debug`
- y aparte se especifican los host permitidos, en el caso de la aplicacion se permite cualquier host

`ApplicationUser.cs`
- esta clase representa a los usuarios, no es necesaria en muchos proyectos pero cesar recomienda usarla para poder agregar propiedades adicionales a los usuarios en el futuro si es necesario
- esta tiene solo dos propiedades, `DisplayName` y `CreatedAtUtc`

`ApplicationDbContext.cs`
- si tenemos mas de una base de datos debemos de tener multiples clases de contexto, una por cada base de datos
- por convencion en .net se le pone este nombre
- si estamos usando tablas "custom" debemos de heredar el constructor de la clase padre y pasarle el parametro `options` al constructor de la clase padre, de lo contrario no funcionara correctamente
- para implementar la nueva tabla debemos de sobreescribir el metodo `OnModelCreating` y llamar al metodo `base.OnModelCreating(modelBuilder)` para que se ejecuten las configuraciones de la clase padre, de lo contrario no funcionara correctamente
- en el framework se llama en singular y en la base de datos se llama en plural 

`Category.cs`
- al escribir la propiedad ID automaticamente se asigna como una llave primaria, teniendo q ser unica, requerida y autoincremental

`Add-Migration`
`Update-DataBase`

`AutoMapperProfile`
- aqui se configura el automapper para mapear los objetos de un tipo a otro, en este caso de `Category` a `CategoryDTO` y viceversa

`RegisterUserDTO`
- ya no supe q pedo

`AuthenticationResponse` 
- esta clase representa la respuesta que se envia al cliente cuando se autentica un usuario, contiene el token JWT y la fecha de expiracion del token

`AccountsController`
- pasa algo primero y despues es la inyeccion de dependencias
- despues se inicializa la inyeccion de dependencias con el contructor
- el primer endpoint es register
	- este es un metodo asincrono
- el metodo build token es privado para que los usuarions no puedan acceder a el mediante un endpoint

`Category.cs`
- id no agarra como llave primaria si esta escrito en minuscula y el '?' en el string de descripcion es para hacer que sea opcional y que los warnings desaparezcan

`CategoriesController.cs`
- aca se definen los endpoints, el get, get(id), get(name), post, put(id), delete(id)
- la linea await context.savechangesasync es necesaria para que la base de datos se actualice y se guarden los cambios