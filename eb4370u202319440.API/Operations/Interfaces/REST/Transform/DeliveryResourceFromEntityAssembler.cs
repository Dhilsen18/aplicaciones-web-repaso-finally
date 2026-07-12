using eb4370u202319440.API.Operations.Domain.Model.Aggregates;
using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;
using eb4370u202319440.API.Operations.Interfaces.REST.Resources;

namespace eb4370u202319440.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles delivery REST resources from domain entities.
/// </summary>
public static class DeliveryResourceFromEntityAssembler
{
    /// <summary>
    /// Maps a delivery entity to its REST resource.
    /// </summary>
    /// <param name="entity">The delivery entity.</param>
    /// <returns>The assembled resource.</returns>
    public static DeliveryResource ToResourceFromEntity(Delivery entity) =>
        new(entity.Id, entity.CustomerId, entity.RiderId, entity.ScheduledAt, ToApiState(entity.State));

    private static string ToApiState(DeliveryState state) =>
        state switch
        {
            DeliveryState.Pending => "PENDING",
            DeliveryState.Scheduled => "SCHEDULED",
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
}
