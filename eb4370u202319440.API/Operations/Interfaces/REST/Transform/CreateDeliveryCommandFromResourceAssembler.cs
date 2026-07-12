using eb4370u202319440.API.Operations.Domain.Model.Commands;
using eb4370u202319440.API.Operations.Domain.Model.ValueObjects;
using eb4370u202319440.API.Operations.Interfaces.REST.Resources;

namespace eb4370u202319440.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles delivery commands from REST resources.
/// </summary>
public static class CreateDeliveryCommandFromResourceAssembler
{
    /// <summary>
    /// Maps a create delivery resource to its application command.
    /// </summary>
    /// <param name="riderId">The rider identifier from the route.</param>
    /// <param name="resource">The incoming resource.</param>
    /// <returns>The assembled command.</returns>
    public static CreateDeliveryCommand ToCommandFromResource(int riderId, CreateDeliveryResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource);

        return new CreateDeliveryCommand(resource.CustomerId, riderId, ParseDeliveryState(resource.State));
    }

    private static DeliveryState ParseDeliveryState(string value) =>
        value?.ToUpperInvariant() switch
        {
            "PENDING" => DeliveryState.Pending,
            "SCHEDULED" => DeliveryState.Scheduled,
            _ => throw new ArgumentException($"Invalid delivery state: {value}", nameof(value))
        };
}
