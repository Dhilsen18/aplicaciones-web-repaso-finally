# URBANFOOD API

Proyecto del examen final de Backend Software Development. Desarrollé una RESTful API en **C# / .NET 9** para **URBANFOOD**, plataforma de delivery urbano en Lima.

## Descripción

La API gestiona **riders** (repartidores) y **deliveries** (entregas) con las reglas de negocio del enunciado. Los customers vienen precargados en MySQL.

## Arquitectura

Implementé **DDD + CQRS** con estos bounded contexts:

- **Logistics** → aggregate `Rider`
- **Operations** → aggregate `Delivery` y entity `Customer`
- **Shared** → `Result`, `GlobalExceptionHandler`, convenciones EF Core

Capas por contexto: `Domain`, `Application`, `Infrastructure`, `Interfaces/REST`

Patrones usados: Assembler, ACL, Fluent API, snake_case en BD.

## Requisitos

- .NET 9 SDK
- MySQL Server local

## Base de datos

```sql
CREATE DATABASE IF NOT EXISTS urbanfood;
```

Credenciales en `eb4370u202319440.API/appsettings.Development.json`:

```json
"DefaultConnection": "server=localhost;user=root;password=admin123;database=urbanfood"
```

Al ejecutar la app, EF Core crea las tablas y siembra los customers.

## Cómo ejecutar

```bash
cd eb4370u202319440.API
dotnet restore
dotnet run
```

Puertos configurados en `launchSettings.json`:

| Perfil | URL |
|--------|-----|
| HTTP | http://localhost:5269 |
| HTTPS | https://localhost:7142 |

**Swagger:** https://localhost:7142/swagger

## Endpoints

### Riders

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/v1/riders` | Registrar rider (201) |
| GET | `/api/v1/riders/{id}` | Consultar rider por id |

Ejemplo POST:

```json
{
  "vehiclePlate": "ABC-1234",
  "isAvailable": true,
  "deliveryZone": "LIMA_NORTE"
}
```

### Deliveries

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/v1/riders/{riderId}/deliveries` | Registrar delivery (201) |

Ejemplo POST (`riderId=1`):

```json
{
  "customerId": 1,
  "state": "SCHEDULED"
}
```

## Reglas de negocio

- Placa única con formato `ABC-1234`
- Zonas válidas: `LIMA_NORTE`, `LIMA_SUR`, `LIMA_ESTE`, `LIMA_OESTE`, `CALLAO`
- Solo riders disponibles reciben entregas
- Un customer solo puede tener una delivery activa
- `PENDING` → `scheduledAt = null`
- `SCHEDULED` → `scheduledAt` con fecha/hora actual
- Customers: Carla Rojas, Luis Gutiérrez, Ana Torres

## Autor

**Dhilsen Armil Mallqui Vilca**
