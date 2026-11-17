# API del backend

## URL base

En desarrollo, el backend está disponible en:

- HTTPS: `https://localhost:7031/api`
- HTTP: `http://localhost:5035/api`

Las respuestas usan JSON salvo que se indique lo contrario.

## Autenticación

Para los endpoints protegidos, enviar el token JWT en la cabecera:

```http
Authorization: Bearer {token}
Content-Type: application/json
```

### Registrar usuario

```http
POST /Accounts/register
```

Body:

```json
{
  "email": "usuario@example.com",
  "password": "Password123!"
}
```

Respuesta `200 OK`:

```json
{
  "token": "jwt-token",
  "expiration": "2026-12-01T12:00:00Z",
  "userId": "user-id"
}
```

### Iniciar sesión

```http
POST /Accounts/login
```

Body:

```json
{
  "email": "usuario@example.com",
  "password": "Password123!"
}
```

Respuesta `200 OK`: igual que en el registro.

### Renovar token

```http
GET /Accounts
```

Requiere autenticación y devuelve un nuevo token JWT.

## Ingredientes

| Método | Endpoint | Descripción |
|---|---|---|
| `GET` | `/Ingredients` | Obtener todos los ingredientes |
| `GET` | `/Ingredients/{id}` | Obtener un ingrediente por ID |
| `GET` | `/Ingredients/{name}` | Obtener un ingrediente por nombre |
| `POST` | `/Ingredients` | Crear un ingrediente |
| `PUT` | `/Ingredients/{id}` | Actualizar un ingrediente |
| `DELETE` | `/Ingredients/{id}` | Eliminar un ingrediente |

### Crear o actualizar un ingrediente

```json
{
  "name": "Harina",
  "description": "Harina de trigo"
}
```

## Recetas

| Método | Endpoint | Descripción |
|---|---|---|
| `GET` | `/Recipes` | Obtener todas las recetas con ingredientes y categorías |
| `GET` | `/Recipes/{id}` | Obtener una receta por ID |
| `GET` | `/Recipes/{name}` | Obtener una receta por nombre |
| `POST` | `/Recipes` | Crear una receta |
| `PUT` | `/Recipes/{id}` | Actualizar una receta |
| `DELETE` | `/Recipes/{id}` | Eliminar una receta |

### Crear una receta

```json
{
  "name": "Pasta boloñesa",
  "description": "Pasta con salsa de carne",
  "ingredients": [
	{
	  "ingredientId": 1,
	  "quantity": 250,
	  "unit": "g"
	},
	{
	  "ingredientId": 2,
	  "quantity": 300,
	  "unit": "g"
	}
  ],
  "categoryIds": [1, 2]
}
```

### Respuesta de una receta

```json
{
  "id": 1,
  "name": "Pasta boloñesa",
  "description": "Pasta con salsa de carne",
  "createdAtUtc": "2026-11-10T12:00:00Z",
  "ingredients": [
	{
	  "ingredientId": 1,
	  "ingredientName": "Pasta",
	  "quantity": 250,
	  "unit": "g"
	}
  ],
  "categoryIds": [1, 2]
}
```

En `PUT /Recipes/{id}`, las listas `ingredients` y `categoryIds` sustituyen las relaciones existentes.

## Categorías

| Método | Endpoint | Descripción |
|---|---|---|
| `GET` | `/Categories` | Obtener todas las categorías con sus IDs de recetas |
| `GET` | `/Categories/{id}` | Obtener una categoría por ID |
| `GET` | `/Categories/{name}` | Obtener una categoría por nombre |
| `POST` | `/Categories` | Crear una categoría |
| `PUT` | `/Categories/{id}` | Actualizar una categoría |
| `DELETE` | `/Categories/{id}` | Eliminar una categoría |

### Crear una categoría

```json
{
  "name": "Pasta",
  "description": "Recetas de pasta",
  "recipeIds": [1, 3]
}
```

### Respuesta de una categoría

```json
{
  "id": 1,
  "name": "Pasta",
  "description": "Recetas de pasta",
  "createdAtUtc": "2026-11-10T12:00:00Z",
  "recipeIds": [1, 3]
}
```

En `PUT /Categories/{id}`, la lista `recipeIds` sustituye las recetas asociadas actualmente.

## Códigos HTTP

| Código | Significado |
|---|---|
| `200` | Operación correcta |
| `201` | Recurso creado |
| `204` | Operación correcta sin contenido |
| `400` | Datos inválidos o IDs inexistentes |
| `401` | Token ausente o no válido |
| `404` | Recurso no encontrado |
