using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;

namespace eb4370u202319440.API.Logistics.Domain.Model.Commands;

/// <summary>
/// Command to create a new rider.
/// </summary>
/// <param name="VehiclePlate">The rider vehicle plate.</param>
/// <param name="IsAvailable">Whether the rider is available for assignments.</param>
/// <param name="DeliveryZone">The rider delivery zone.</param>
public record CreateRiderCommand(VehiclePlate VehiclePlate, bool IsAvailable, DeliveryZone DeliveryZone);
