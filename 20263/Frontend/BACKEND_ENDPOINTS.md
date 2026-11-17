# API del backend para el frontend

Documento de integración para el agente frontend.

## URL base

La URL depende del perfil de ejecución de ASP.NET Core. El frontend debe configurarla mediante una variable de entorno, por ejemplo:

```text
VITE_API_URL=https://localhost:5001
```

Todas las rutas empiezan por `/api`.

## Autenticación

El backend utiliza JWT Bearer. Para los endpoints protegidos enviar:

```http
Authorization: Bearer <token>
```

El token se obtiene con `POST /api/Accounts/login` o `POST /api/Accounts/register`.

Actualmente requieren autenticación:

- `GET /api/Accounts`
- `POST /api/Recipes/{recipeId}/comments`

El resto de endpoints documentados no tiene `[Authorize]`.

---

## Cuentas

### Registrar usuario

```http
POST /api/Accounts/register
Content-Type: application/json
```

Body:

```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123!"
}
```

Respuesta `200 OK`:

```json
{
  "token": "eyJhbGciOi...",
  "expiration": "2026-12-11T12:00:00Z",
  "userId": "id-del-usuario"
}
```

Errores habituales:

- `400 Bad Request`: datos inválidos o errores de Identity.

### Iniciar sesión

```http
POST /api/Accounts/login
Content-Type: application/json
```

Body:

```json
{
  "email": "usuario@ejemplo.com",
  "password": "Password123!"
}
```

Respuesta `200 OK`: mismo formato que el registro.

Respuesta de credenciales incorrectas: `400 Bad Request`.

### Renovar token

```http
GET /api/Accounts
Authorization: Bearer <token>
```

Respuesta `200 OK`: nuevo objeto de autenticación.

---

## Recetas

### Listar recetas

```http
GET /api/Recipes
```

Respuesta `200 OK`:

```json
[
  {
	"id": 1,
	"name": "Pasta",
	"description": "Pasta con verduras",
	"createdAtUtc": "2026-11-11T12:00:00Z",
	"ingredients": [
	  {
		"ingredientId": 2,
		"ingredientName": "Tomate",
		"quantity": 2,
		"unit": "unidad"
	  }
	],
	"categoryIds": [1, 3],
	"comments": [
	  {
		"id": 10,
		"text": "Muy buena receta",
		"createdAtUtc": "2026-11-11T13:00:00Z",
		"userId": "user-id",
		"userName": "usuario@ejemplo.com",
		"displayName": "Usuario"
	  }
	]
  }
]
```

### Obtener receta por ID

```http
GET /api/Recipes/{id}
```

Ejemplo:

```http
GET /api/Recipes/1
```

Respuesta: un objeto `RecipeDTO` con ingredientes, categorías y comentarios.

### Obtener receta por nombre

```http
GET /api/Recipes/{name}
```

Ejemplo:

```http
GET /api/Recipes/Pasta
```

El nombre utiliza la restricción alfabética del backend.

### Crear receta

```http
POST /api/Recipes
Content-Type: application/json
```

Body:

```json
{
  "name": "Pasta",
  "description": "Pasta con verduras",
  "ingredients": [
	{
	  "ingredientId": 2,
	  "quantity": 2,
	  "unit": "unidad"
	}
  ],
  "categoryIds": [1, 3]
}
```

Validaciones:

- `name`: obligatorio, entre 2 y 60 caracteres.
- `description`: máximo 250 caracteres.
- `ingredientId`: mayor que 0.
- `quantity`: mayor que 0.
- `unit`: obligatorio, máximo 30 caracteres.
- No se puede repetir un ingrediente.
- Los ingredientes y categorías deben existir.

Respuesta: `201 Created` con la receta creada.

### Actualizar receta

```http
PUT /api/Recipes/{id}
Content-Type: application/json
```

Body: igual que para crear una receta.

Respuesta: `204 No Content`.

### Eliminar receta

```http
DELETE /api/Recipes/{id}
```

Respuesta: `204 No Content`.

---

## Comentarios de recetas

### Listar comentarios

```http
GET /api/Recipes/{recipeId}/comments
```

No requiere autenticación.

Respuesta `200 OK`:

```json
[
  {
	"id": 10,
	"text": "Muy buena receta",
	"createdAtUtc": "2026-11-11T13:00:00Z",
	"userId": "user-id",
	"userName": "usuario@ejemplo.com",
	"displayName": "Usuario"
  }
]
```

Los comentarios se devuelven ordenados del más reciente al más antiguo.

El frontend debe mostrar el autor usando preferentemente:

```typescript
comment.displayName || comment.userName
```

### Crear comentario

```http
POST /api/Recipes/{recipeId}/comments
Authorization: Bearer <token>
Content-Type: application/json
```

Body:

```json
{
  "text": "Muy buena receta"
}
```

Validaciones:

- `text`: obligatorio.
- Longitud mínima: 1 carácter.
- Longitud máxima: 1000 caracteres.
- El usuario se obtiene del JWT; no enviar `userId` desde el frontend.

Respuesta `201 Created`:

```json
{
  "id": 10,
  "text": "Muy buena receta",
  "createdAtUtc": "2026-11-11T13:00:00Z",
  "userId": "user-id",
  "userName": "usuario@ejemplo.com",
  "displayName": "Usuario"
}
```

Errores:

- `400 Bad Request`: texto inválido.
- `401 Unauthorized`: token ausente, inválido o sin identificador de usuario.
- `404 Not Found`: la receta no existe.

---

## Ingredientes

### Listar ingredientes

```http
GET /api/Ingredients
```

### Obtener ingrediente por ID

```http
GET /api/Ingredients/{id}
```

### Obtener ingrediente por nombre

```http
GET /api/Ingredients/{name}
```

### Crear ingrediente

```http
POST /api/Ingredients
Content-Type: application/json
```

Body:

```json
{
  "name": "Tomate",
  "description": "Tomate fresco"
}
```

`name` es obligatorio y debe tener entre 2 y 60 caracteres. `description` admite hasta 250 caracteres.

Respuesta: `201 Created` con el ingrediente creado.

### Actualizar ingrediente

```http
PUT /api/Ingredients/{id}
Content-Type: application/json
```

Body: igual que para crear.

Respuesta: `204 No Content`.

### Eliminar ingrediente

```http
DELETE /api/Ingredients/{id}
```

Respuesta: `204 No Content`.

Respuesta de ingrediente:

```json
{
  "id": 2,
  "name": "Tomate",
  "description": "Tomate fresco",
  "createdAtUtc": "2026-11-11T12:00:00Z"
}
```

---

## Categorías

### Listar categorías

```http
GET /api/Categories
```

### Obtener categoría por ID

```http
GET /api/Categories/{id}
```

### Obtener categoría por nombre

```http
GET /api/Categories/{name}
```

### Crear categoría

```http
POST /api/Categories
Content-Type: application/json
```

Body:

```json
{
  "name": "Postres",
  "description": "Recetas dulces",
  "recipeIds": [1, 2]
}
```

`name` es obligatorio y debe tener entre 2 y 60 caracteres. `description` admite hasta 250 caracteres.

Respuesta: `201 Created` con la categoría creada.

### Actualizar categoría

```http
PUT /api/Categories/{id}
Content-Type: application/json
```

Body: igual que para crear.

Respuesta: `204 No Content`.

### Eliminar categoría

```http
DELETE /api/Categories/{id}
```

Respuesta: `204 No Content`.

Respuesta de categoría:

```json
{
  "id": 1,
  "name": "Postres",
  "description": "Recetas dulces",
  "createdAtUtc": "2026-11-11T12:00:00Z",
  "recipeIds": [1, 2]
}
```

---

## Tratamiento recomendado en el frontend

| Estado HTTP | Comportamiento recomendado |
|---|---|
| `200` | Procesar la respuesta normalmente. |
| `201` | Actualizar la vista con el recurso creado. |
| `204` | Confirmar la operación sin leer cuerpo. |
| `400` | Mostrar los errores de validación devueltos por el backend. |
| `401` | Eliminar el token, solicitar login y no reintentar automáticamente sin renovar sesión. |
| `404` | Mostrar que el recurso no existe. |
| `500` | Mostrar un error genérico y registrar el detalle para depuración. |

## Cabeceras recomendadas

Para peticiones JSON:

```http
Accept: application/json
Content-Type: application/json
```

Para endpoints protegidos añadir también:

```http
Authorization: Bearer <token>
```
