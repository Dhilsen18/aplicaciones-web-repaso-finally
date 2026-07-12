# URBANFOOD API — eb4370u202319440.API

Para el examen final de Backend Software Development desarrollé esta API REST con **C# y .NET 9**, basada en el caso **URBANFOOD** (plataforma de delivery urbano en Lima).

La solución expone los endpoints de **riders** y **deliveries**, persiste la información en **MySQL** y aplica las reglas de negocio del enunciado.

## ¿Qué hace el proyecto?

La API permite:

- Registrar y consultar **riders** (repartidores).
- Registrar **deliveries** (entregas) asociadas a un rider.
- Validar reglas como placa única, zonas permitidas, rider disponible y un solo delivery activo por customer.

Los **customers** ya vienen cargados en base de datos:

| id | firstName | lastName | deliveryZone |
|----|-----------|----------|--------------|
| 1 | Carla | Rojas | LIMA_NORTE |
| 2 | Luis | Gutiérrez | LIMA_OESTE |
| 3 | Ana | Torres | CALLAO |

## Arquitectura que usé

Organicé el código con **Domain-Driven Design (DDD)** y **CQRS**, separando bounded contexts:

- **Logistics** → aggregate root `Rider`
- **Operations** → aggregate root `Delivery` y entity `Customer`
- **Shared** → elementos comunes (`Result`, `GlobalExceptionHandler`, convenciones de persistencia)

Cada contexto tiene estas capas:

- `Domain` (aggregates, commands, queries, value objects)
- `Application` (command/query services)
- `Infrastructure` (EF Core + MySQL)
- `Interfaces/REST` (controllers, resources, assemblers)

Patrones que apliqué:

- **CQRS** para separar escritura y lectura.
- **Assembler** para mapear requests/responses.
- **ACL** para que Operations consulte disponibilidad de riders en Logistics.
- **Fluent API** para el mapeo ORM.
- **snake_case** y tablas en plural en MySQL.

## Tecnologías

- C# / .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- MySQL (esquema `urbanfood`)
- Swagger / OpenAPI

## Requisitos previos

- .NET 9 SDK instalado
- MySQL Server corriendo en local

## Configuración de base de datos

1. Crear la base de datos:

```sql
CREATE DATABASE IF NOT EXISTS urbanfood;
```

2. Revisar la cadena de conexión en `appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;user=root;password=admin123;database=urbanfood"
}
```

3. Al iniciar la aplicación, EF Core crea las tablas y siembra los customers automáticamente.

## Cómo ejecutar

Desde la carpeta del proyecto:

```bash
dotnet restore
dotnet run
```

Puertos definidos en `Properties/launchSettings.json`:

| Perfil | URL |
|--------|-----|
| HTTP | http://localhost:5269 |
| HTTPS | https://localhost:7142 |

**Swagger:** https://localhost:7142/swagger

## Endpoints implementados

### 1. Riders

**POST** `/api/v1/riders` — registra un rider (responde 201)

```json
{
  "vehiclePlate": "ABC-1234",
  "isAvailable": true,
  "deliveryZone": "LIMA_NORTE"
}
```

**GET** `/api/v1/riders/{id}` — consulta un rider por id

Ejemplo: `/api/v1/riders/1`

### 2. Deliveries

**POST** `/api/v1/riders/{riderId}/deliveries` — registra una entrega (responde 201)

Ejemplo con `riderId = 1`:

```json
{
  "customerId": 1,
  "state": "SCHEDULED"
}
```

También se puede usar `"state": "PENDING"` (en ese caso `scheduledAt` queda en `null`).

## Cómo probar en Swagger

1. Abrir https://localhost:7142/swagger
2. Crear un rider con **POST /api/v1/riders**
3. Copiar el `id` devuelto y probar **GET /api/v1/riders/{id}**
4. Crear un delivery con **POST /api/v1/riders/{riderId}/deliveries**

En Swagger dejé datos de ejemplo para facilitar las pruebas. Para `deliveryZone` solo usar: `LIMA_NORTE`, `LIMA_SUR`, `LIMA_ESTE`, `LIMA_OESTE` o `CALLAO`.

## Reglas de negocio

- No se permiten dos riders con la misma placa.
- Formato de placa: `ABC-1234` (3 letras mayúsculas, guión, 4 dígitos).
- Solo riders con `isAvailable = true` pueden recibir deliveries.
- Un customer no puede tener más de una delivery activa.
- `PENDING` → `scheduledAt = null`
- `SCHEDULED` → `scheduledAt` se llena con la fecha/hora actual.
- Los campos de auditoría (`createdAt`, `updatedAt`) se guardan en BD pero no se devuelven en la API.

## Autor

**Dhilsen Armil Mallqui Vilca**
