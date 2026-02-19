# Cirkula Stores API
API REST desarrollada en **ASP.NET Core 8** como solución a la prueba técnica de Cirkula. Permite gestionar tiendas mediante operaciones CRUD completas, calcular la distancia desde un punto de origen hasta cada tienda, e indicar si la tienda se encuentra abierta en el momento de la consulta.

---

## Tecnologías utilizadas

| Tecnología | Versión | Rol |
|---|---|---|
| ASP.NET Core Web API | 8.0 | Framework principal |
| Entity Framework Core | 8.0 | ORM para acceso a datos |
| SQLite | — | Base de datos embebida |
| Swashbuckle (Swagger) | 6.5 | Documentación interactiva |

---

## Estructura del proyecto

```
CirkulaStoresApi/
├── Controllers/
│   └── StoresController.cs     # Endpoints CRUD + lógica de negocio
├── Data/
│   └── AppDbContext.cs          # DbContext de EF Core + seed data
├── DTOs/
│   └── StoreDto.cs              # Objetos de transferencia (Request / Response)
├── Migrations/                  # Migraciones generadas por EF Core
├── Models/
│   └── Store.cs                 # Modelo de datos (entidad)
├── appsettings.json             # Configuración: cadena de conexión SQLite
├── CirkulaStoresApi.csproj      # Definición del proyecto y paquetes NuGet
└── Program.cs                   # Configuración de servicios y pipeline HTTP
```

---

## Requisitos previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Git](https://git-scm.com/) *(para clonar el repositorio)*
- Postman, curl, o cualquier cliente HTTP *(para probar los endpoints)*

---

## Instalación y puesta en marcha

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd CirkulaStoresApi
```

### 2. Restaurar dependencias

```bash
dotnet restore
```

### 3. Ejecutar la aplicación

```bash
dotnet run
```

> Al iniciar, la aplicación **crea automáticamente** la base de datos SQLite (`stores.db`) y aplica las migraciones con datos de ejemplo (seed). No se requiere ningún paso adicional de configuración.

La API queda disponible en:

```
http://localhost:5050
```

La interfaz Swagger (documentación interactiva) se abre directamente en:

```
http://localhost:5050
```

---

## Modelo de datos

La entidad principal es `Store`:

| Campo | Tipo | Descripción |
|---|---|---|
| `Id` | int | Identificador único (autoincremental) |
| `Name` | string | Nombre de la tienda |
| `BannerUrl` | string? | URL de la imagen de banner |
| `Latitude` | double | Latitud geográfica de la tienda |
| `Longitude` | double | Longitud geográfica de la tienda |
| `OpenTime` | string | Hora de apertura en formato 24h `"HH:mm"` |
| `CloseTime` | string | Hora de cierre en formato 24h `"HH:mm"` |

> `OpenTime` y `CloseTime` se **almacenan** en formato 24h (`"09:00"`) y se **devuelven** en formato 12h (`"09:00 AM"`) en las respuestas del GET.

---

## Endpoints disponibles

### `GET /api/stores`

Devuelve todas las tiendas con la distancia calculada desde el punto de origen y el estado de apertura en tiempo real.

**Query params requeridos:**

| Parámetro | Tipo | Descripción |
|---|---|---|
| `latitude` | double | Latitud del punto de origen |
| `longitude` | double | Longitud del punto de origen |

**Ejemplo de request:**
```
GET http://localhost:5050/api/stores?latitude=-34.6037&longitude=-58.3816
```

**Ejemplo de respuesta:**
```json
{
  "stores": [
    {
      "id": 1,
      "name": "Tienda Centro",
      "bannerUrl": "https://via.placeholder.com/800x200?text=Tienda+Centro",
      "latitude": -34.6037,
      "longitude": -58.3816,
      "openTime": "09:00 AM",
      "closeTime": "07:00 PM",
      "distanceInKm": 0.0,
      "isOpen": true
    },
    {
      "id": 3,
      "name": "Tienda Sur",
      "bannerUrl": "https://via.placeholder.com/800x200?text=Tienda+Sur",
      "latitude": -34.67,
      "longitude": -58.36,
      "openTime": "08:00 AM",
      "closeTime": "06:00 PM",
      "distanceInKm": 7.63,
      "isOpen": true
    }
  ]
}
```

> Los resultados se ordenan por `distanceInKm` de menor a mayor.

---

### `GET /api/stores/{id}`

Obtiene una tienda por su ID.

**Ejemplo:**
```
GET http://localhost:5050/api/stores/1
```

**Respuesta exitosa (`200`):**
```json
{
  "id": 1,
  "name": "Tienda Centro",
  "bannerUrl": "https://via.placeholder.com/800x200?text=Tienda+Centro",
  "latitude": -34.6037,
  "longitude": -58.3816,
  "openTime": "09:00",
  "closeTime": "19:00"
}
```

**Si no existe (`404`):**
```json
{
  "message": "No se encontró la tienda con ID 99."
}
```

---

### `POST /api/stores`

Crea una nueva tienda.

**Headers:**
```
Content-Type: application/json
```

**Body:**
```json
{
  "name": "Tienda Nueva",
  "bannerUrl": "https://example.com/banner.jpg",
  "latitude": -34.615,
  "longitude": -58.370,
  "openTime": "08:00",
  "closeTime": "21:00"
}
```

**Respuesta exitosa (`201 Created`):**
```json
{
  "id": 4,
  "name": "Tienda Nueva",
  "bannerUrl": "https://example.com/banner.jpg",
  "latitude": -34.615,
  "longitude": -58.37,
  "openTime": "08:00",
  "closeTime": "21:00"
}
```

**Si el formato de hora es inválido (`400 Bad Request`):**
```json
{
  "message": "OpenTime y CloseTime deben tener formato 24h 'HH:mm' (ej: '09:00')."
}
```

---

### `PUT /api/stores/{id}`

Actualiza todos los campos de una tienda existente.

**Ejemplo:**
```
PUT http://localhost:5050/api/stores/1
```

**Headers:**
```
Content-Type: application/json
```

**Body:**
```json
{
  "name": "Tienda Centro Actualizada",
  "bannerUrl": "https://example.com/nuevo-banner.jpg",
  "latitude": -34.6037,
  "longitude": -58.3816,
  "openTime": "10:00",
  "closeTime": "22:00"
}
```

**Respuesta exitosa:** `204 No Content`

---

### `DELETE /api/stores/{id}`

Elimina una tienda por su ID.

**Ejemplo:**
```
DELETE http://localhost:5050/api/stores/1
```

**Respuesta exitosa:** `204 No Content`

**Si no existe (`404`):**
```json
{
  "message": "No se encontró la tienda con ID 1."
}
```

---

## Lógica de negocio

### Cálculo de distancia — Fórmula de Haversine

La distancia entre el punto de origen (enviado en la query) y cada tienda se calcula usando la **fórmula de Haversine**, que considera la curvatura de la Tierra para obtener la distancia real sobre la superficie terrestre en kilómetros.

```
a = sin²(Δlat/2) + cos(lat1) · cos(lat2) · sin²(Δlon/2)
c = 2 · atan2(√a, √(1−a))
d = R · c         (R = 6371 km)
```

El resultado se redondea a 2 decimales.

### Estado de apertura — `isOpen`

Se compara la hora actual del servidor (`DateTime.Now`) con el rango `openTime–closeTime` de cada tienda. Soporta correctamente horarios que **cruzan la medianoche** (ej: una tienda que abre a las `22:00` y cierra a las `02:00`).

```
Horario normal   (09:00 – 19:00): isOpen = horaActual >= 09:00 AND horaActual <= 19:00
Cruce medianoche (22:00 – 02:00): isOpen = horaActual >= 22:00 OR  horaActual <= 02:00
```

---

## Probando con Postman

1. Abrir Postman y crear una nueva colección llamada `Cirkula API`.
2. Importar las siguientes requests:

| # | Nombre | Método | URL |
|---|--------|--------|-----|
| 1 | Listar tiendas | GET | `http://localhost:5050/api/stores?latitude=-34.6037&longitude=-58.3816` |
| 2 | Obtener tienda | GET | `http://localhost:5050/api/stores/1` |
| 3 | Crear tienda | POST | `http://localhost:5050/api/stores` |
| 4 | Actualizar tienda | PUT | `http://localhost:5050/api/stores/1` |
| 5 | Eliminar tienda | DELETE | `http://localhost:5050/api/stores/1` |

> Para los requests **POST** y **PUT**: en la pestaña `Body` seleccionar `raw` → `JSON` y pegar el body correspondiente.

---

## Probando con Swagger UI

Con el servidor corriendo, abrí el navegador en:

```
http://localhost:5050
```

Swagger muestra todos los endpoints documentados y permite ejecutarlos directamente desde la interfaz sin necesidad de herramientas externas.

---

## Configuración de la base de datos

La cadena de conexión se encuentra en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=stores.db"
  }
}
```

El archivo `stores.db` se genera automáticamente en la raíz del proyecto al ejecutar la aplicación por primera vez. Las migraciones y el seed de datos iniciales se aplican sin intervención manual gracias a `db.Database.Migrate()` en el `Program.cs`.

---

## Datos de ejemplo (Seed)

Al iniciar la aplicación por primera vez se insertan automáticamente 3 tiendas de ejemplo:

| ID | Nombre | Apertura | Cierre |
|----|--------|----------|--------|
| 1 | Tienda Centro | 09:00 | 19:00 |
| 2 | Tienda Norte | 10:00 | 20:30 |
| 3 | Tienda Sur | 08:00 | 18:00 |
