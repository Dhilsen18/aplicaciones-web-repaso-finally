using Swashbuckle.AspNetCore.Annotations;

namespace eb4370u202319440.API.Logistics.Interfaces.REST.Resources;

/// <summary>
/// Resource used to create a rider.
/// </summary>
/// <param name="VehiclePlate">The rider vehicle plate.</param>
/// <param name="IsAvailable">Whether the rider is available.</param>
/// <param name="DeliveryZone">The rider delivery zone.</param>
[SwaggerSchema(
    Description = "Payload to register a rider. Example: vehiclePlate=ABC-1234, isAvailable=true, deliveryZone=LIMA_NORTE")]
public record CreateRiderResource(
    [SwaggerParameter(Description = "Plate format ABC-1234 (e.g. ABC-1234)")]
    string VehiclePlate,
    [SwaggerParameter(Description = "true if the rider can receive deliveries (e.g. true)")]
    bool IsAvailable,
    [SwaggerParameter(Description = "Valid zone (e.g. LIMA_NORTE)")]
    string DeliveryZone);
