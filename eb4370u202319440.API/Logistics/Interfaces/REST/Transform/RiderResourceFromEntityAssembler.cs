using eb4370u202319440.API.Logistics.Domain.Model.Aggregates;
using eb4370u202319440.API.Logistics.Domain.Model.ValueObjects;
using eb4370u202319440.API.Logistics.Interfaces.REST.Resources;

namespace eb4370u202319440.API.Logistics.Interfaces.REST.Transform;

/// <summary>
/// Assembles rider REST resources from domain entities.
/// </summary>
public static class RiderResourceFromEntityAssembler
{
    /// <summary>
    /// Maps a rider entity to its REST resource.
    /// </summary>
    /// <param name="entity">The rider entity.</param>
    /// <returns>The assembled resource.</returns>
    public static RiderResource ToResourceFromEntity(Rider entity) =>
        new(entity.Id, entity.VehiclePlate.Value, entity.IsAvailable,
            DeliveryZoneMapper.ToApiValue(entity.DeliveryZone));
}
