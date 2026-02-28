# UrbanBase-api

API con autenticacion JWT para la aplicación UrbanBase la cual es una aplicacion de gestion de inmobiliaria, con funcionalidades de CRUD para propiedades, usuarios y reportes simples

## Antes de empezar
1. Configurar `appsettings.json` con la cadena de conexión a la base de datos y la clave secreta para JWT.
2. Ejecutar las migraciones para crear la base de datos, los schemas, las tablas, sps y los datos iniciales, estos se encuentran en la carpeta `scripts` y se ejecutan en orden.

## Endpoints

### Auth

| Método | Endpoint | Descripción | Autorización |
|---|---|---|---|
| POST | `/api/v1/Auth/login` | Inicia sesión y retorna JWT con rol (`Admin` o `User`). | Pública |

### Propiedades

| Método | Endpoint | Descripción | Autorización |
|---|---|---|---|
| GET | `/api/v1/Propiedades` | Lista todas las propiedades. | Admin / User |
| GET | `/api/v1/Propiedades/{id}` | Obtiene una propiedad por ID. | Admin / User |
| POST | `/api/v1/Propiedades` | Crea una nueva propiedad. | Solo Admin |
| PUT | `/api/v1/Propiedades/{id}` | Actualiza una propiedad existente. | Solo Admin |
| DELETE | `/api/v1/Propiedades/{id}` | Elimina una propiedad por ID. | Solo Admin |

### Agentes

| Método | Endpoint | Descripción | Autorización |
|---|---|---|---|
| GET | `/api/v1/Agentes` | Lista todos los agentes. | Admin / User |
| GET | `/api/v1/Agentes/{id}` | Obtiene un agente por ID. | Admin / User |
| POST | `/api/v1/Agentes` | Crea un nuevo agente. | Solo Admin |
| PUT | `/api/v1/Agentes/{id}` | Actualiza un agente existente. | Solo Admin |
| DELETE | `/api/v1/Agentes/{id}` | Desactiva un agente (soft-delete). | Solo Admin |

### Reportes

| Método | Endpoint | Descripción | Autorización |
|---|---|---|---|
| GET | `/api/v1/Reportes/propiedades-por-tipo` | Reporte paginado de propiedades por tipo, con filtro opcional y ordenamiento. | Admin / User |
| GET | `/api/v1/Reportes/propiedades-mayor-precio` | Reporte paginado de propiedades de mayor precio con orden asc/desc. | Admin / User |

### Parámetros de consulta útiles (Reportes)

- `page`: número de página.
- `pageSize`: tamaño de página.
- `sortDir`: dirección de orden (`asc` o `desc`).
- `sortBy`: columna de orden (en `propiedades-por-tipo`).
- `tipoPropiedadFiltro`: filtro por tipo de propiedad (opcional, en `propiedades-por-tipo`).

## Cómo funciona la paginación

Los endpoints de `Reportes` devuelven una respuesta paginada dentro de `data`.

### Estructura de respuesta paginada

Campos comunes en `data`:

- `items`: lista de registros de la página actual.
- `page`: página actual solicitada.
- `pageSize`: cantidad de elementos por página.
- `totalCount`: total de registros que cumplen el filtro.
- `totalPages`: total de páginas disponibles.
- `hasNextPage`: `true` si existe una página siguiente.
- `hasPreviousPage`: `true` si existe una página anterior.

Ejemplo (respuesta simplificada):

```json
{
	"data": {
		"items": [
			{ "id": 10, "titulo": "Casa Centro", "precioBase": 250000 }
		],
		"page": 1,
		"pageSize": 5,
		"totalCount": 23,
		"totalPages": 5,
		"hasNextPage": true,
		"hasPreviousPage": false
	}
}
```

### Parámetros y cómo usarlos

- `page`: inicia en `1`.
- `pageSize`: define cuántos resultados quieres por página (por ejemplo `3`, `5`, `10`).
- `sortDir`: orden de resultados, solo `asc` o `desc`.
- `sortBy`: columna por la que se ordena (solo en `propiedades-por-tipo`).
- `tipoPropiedadFiltro`: texto para filtrar por tipo (por ejemplo `Casa`) en `propiedades-por-tipo`.

### Ejemplos concretos

1. **Primeros 5 resultados por precio ascendente**

```http
GET /api/v1/Reportes/propiedades-por-tipo?page=1&pageSize=5&sortBy=pro_preciobase&sortDir=asc
```

2. **Solo propiedades tipo "Casa", 3 por página, ordenadas por título**

```http
GET /api/v1/Reportes/propiedades-por-tipo?tipoPropiedadFiltro=Casa&page=1&pageSize=3&sortBy=pro_titulo&sortDir=asc
```

3. **Segunda página de propiedades de mayor precio (descendente)**

```http
GET /api/v1/Reportes/propiedades-mayor-precio?page=2&pageSize=3&sortDir=desc
```

4. **Error por parámetro inválido (`sortDir`)**

```http
GET /api/v1/Reportes/propiedades-mayor-precio?page=1&pageSize=5&sortDir=INVALIDO
```

Retorna `400 Bad Request` por valor no permitido en `sortDir`.
