# URBANFOOD API

Proyecto del examen final para el curso de Backend Software Development. Implementé una RESTful API en **C# / .NET 9** que da soporte a las operaciones de **URBANFOOD**, una plataforma de delivery urbano en Lima.

## Descripción

La API permite gestionar **riders** (repartidores) y **deliveries** (entregas), aplicando las reglas de negocio del caso URBANFOOD. Los clientes ya vienen precargados en la base de datos según lo indicado en el enunciado.

## Arquitectura

Organicé la solución con **Domain-Driven Design (DDD)** y **CQRS**, separando los bounded contexts:

- **Logistics**: aggregate root `Rider`
- **Operations**: aggregate root `Delivery` y entity `Customer`
- **Shared**: componentes comunes (`Result`, `GlobalExceptionHandler`, convenciones de persistencia)

Capas por contexto:

- `Domain` (aggregates, commands, queries, value objects)
- `Application` (command/query services, ACL)
- `Infrastructure` (EF Core + MySQL)
- `Interfaces/REST` (controllers, resources, assemblers)

También usé:

- Patrón **Assembler** para el mapping en la capa REST
- Patrón **Anti-Corruption Layer (ACL)** para que Operations consulte disponibilidad de riders en Logistics
- **Fluent API** para el mapeo ORM
- **EntityFrameworkCore.CreatedUpdatedDate** para auditoría (`CreatedAt`, `UpdatedAt`)
- Convención **snake_case** y tablas en plural

## Requisitos

- .NET 9 SDK
- MySQL Server local

## Configuración de base de datos

1. Crear la base de datos (si no existe):

```sql
CREATE DATABASE IF NOT EXISTS urbanfood;
```

2. Credenciales configuradas en `appsettings.Development.json`:

```json
"DefaultConnection": "server=localhost;user=root;password=admin123;database=urbanfood"
```

3. Al iniciar la aplicación, EF Core crea las tablas y siembra los customers automáticamente.

## Ejecución

```bash
cd eb4370u202319440.API
dotnet restore
dotnet run
```

La API queda disponible en:

- HTTP: `http://localhost:5269`
- HTTPS: `https://localhost:7142`
- Swagger: `https://localhost:7142/swagger`

## Endpoints principales

### Riders

| Método | Ruta | Descripción |
|--------|------|-------------|
| `POST` | `/api/v1/riders` | Registra un rider |
| `GET` | `/api/v1/riders/{id}` | Consulta un rider por id |

**Ejemplo POST rider:**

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
| `POST` | `/api/v1/riders/{riderId}/deliveries` | Registra una entrega para un rider |

**Ejemplo POST delivery:**

```json
{
  "customerId": 1,
  "state": "SCHEDULED"
}
```

## Reglas de negocio implementadas

- Placa única por rider (`ABC-1234`)
- Zonas válidas: `LIMA_NORTE`, `LIMA_SUR`, `LIMA_ESTE`, `LIMA_OESTE`, `CALLAO`
- Solo riders disponibles reciben entregas
- Un customer no puede tener más de una delivery activa
- `PENDING` → `scheduledAt = null`
- `SCHEDULED` → `scheduledAt` se llena con la fecha/hora actual
- Customers precargados: Carla Rojas, Luis Gutiérrez, Ana Torres

## Autor

**Dhilsen Armil Mallqui Vilca**
